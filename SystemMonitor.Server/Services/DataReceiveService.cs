using Microsoft.EntityFrameworkCore;
using SystemMonitor.Server.Controllers;
using SystemMonitor.Server.Storage;

namespace SystemMonitor.Server.Services;

/// <summary>
/// 数据接收服务
/// </summary>
public class DataReceiveService
{
    private readonly ServerDbContext _dbContext;
    private readonly WriteQueueService _writeQueue;
    private readonly ILogger<DataReceiveService> _logger;

    public DataReceiveService(
        ServerDbContext dbContext,
        WriteQueueService writeQueue,
        ILogger<DataReceiveService> logger)
    {
        _dbContext = dbContext;
        _writeQueue = writeQueue;
        _logger = logger;
    }

    /// <summary>
    /// 接收采集数据
    /// </summary>
    public async Task ReceiveMetricAsync(string machineKey, string machineName, DateTime timestamp, MetricsData? metrics)
    {
        // 更新或创建机器记录
        await UpdateMachineAsync(machineKey, machineName);

        // 创建采集数据记录
        var metric = new MachineMetric
        {
            MachineKey = machineKey,
            CreateTime = timestamp,
            CpuUsage = metrics?.CpuUsage,
            CpuTemperature = metrics?.CpuTemperature,
            MemoryUsage = metrics?.MemoryUsage,
            MemoryUsedGB = metrics?.MemoryUsedGB,
            MemoryTotalGB = metrics?.MemoryTotalGB,
            GpuUsage = metrics?.GpuUsage,
            GpuTemperature = metrics?.GpuTemperature,
            DiskUsage = metrics?.DiskUsage
        };

        _logger.LogInformation("收到数据: CPU={Cpu}%, Memory={Memory}%", metric.CpuUsage, metric.MemoryUsage);

        _writeQueue.EnqueueMetric(machineKey, metric);
    }

    /// <summary>
    /// 接收异常记录
    /// </summary>
    public async Task ReceiveExceptionAsync(string machineKey, DateTime timestamp, string type, string level, string description)
    {
        await UpdateMachineAsync(machineKey, null);

        var exception = new MachineException
        {
            MachineKey = machineKey,
            Time = timestamp,
            Type = type,
            Level = level,
            Description = description
        };

        _writeQueue.EnqueueException(machineKey, exception);
    }

    /// <summary>
    /// 接收网络检测结果
    /// </summary>
    public async Task ReceiveNetworkCheckAsync(string machineKey, NetworkCheckData? data)
    {
        await UpdateMachineAsync(machineKey, null);

        var result = new NetworkCheckResult
        {
            MachineKey = machineKey,
            Name = data?.Name ?? string.Empty,
            Ip = data?.Ip ?? string.Empty,
            Port = data?.Port ?? 0,
            Status = data?.Status ?? 0,
            Delay = data?.Delay ?? 0,
            CreateTime = DateTime.Now
        };

        _writeQueue.EnqueueNetworkCheck(machineKey, result);
    }

    /// <summary>
    /// 接收数据库检测结果
    /// </summary>
    public async Task ReceiveDatabaseCheckAsync(string machineKey, DatabaseCheckData? data)
    {
        await UpdateMachineAsync(machineKey, null);

        var result = new DatabaseCheckResult
        {
            MachineKey = machineKey,
            DatabaseType = data?.DatabaseType ?? string.Empty,
            Name = data?.Name ?? string.Empty,
            Server = data?.Server ?? string.Empty,
            Status = data?.Status ?? 0,
            Delay = data?.Delay ?? 0,
            ErrorMessage = data?.ErrorMessage,
            CreateTime = DateTime.Now
        };

        _writeQueue.EnqueueDatabaseCheck(machineKey, result);
    }

    /// <summary>
    /// 接收心跳
    /// </summary>
    public async Task ReceiveHeartbeatAsync(string machineKey, string machineName, DateTime timestamp)
    {
        await UpdateMachineAsync(machineKey, machineName, timestamp);
    }

    /// <summary>
    /// 更新或创建机器记录
    /// </summary>
    private async Task UpdateMachineAsync(string machineKey, string? machineName, DateTime? lastReportTime = null)
    {
        var machine = await _dbContext.Machines
            .FirstOrDefaultAsync(m => m.MachineKey == machineKey);

        if (machine == null)
        {
            machine = new Machine
            {
                MachineKey = machineKey,
                MachineName = machineName ?? machineKey,
                LastReportTime = lastReportTime ?? DateTime.Now,
                Status = 1,
                RegisterTime = DateTime.Now
            };
            _dbContext.Machines.Add(machine);
        }
        else
        {
            if (machineName != null)
                machine.MachineName = machineName;

            machine.LastReportTime = lastReportTime ?? DateTime.Now;
            machine.Status = 1;
        }

        await _dbContext.SaveChangesAsync();
    }

    /// <summary>
    /// 获取所有机器列表
    /// </summary>
    public async Task<List<Machine>> GetMachinesAsync()
    {
        var machines = await _dbContext.Machines
            .OrderByDescending(m => m.LastReportTime)
            .ToListAsync();

        // 动态计算在线状态（超过 2 分钟未上报视为离线）
        var offlineThreshold = DateTime.Now.AddMinutes(-2);
        foreach (var machine in machines)
        {
            machine.Status = machine.LastReportTime > offlineThreshold ? 1 : 0;
        }

        // 更新数据库中的状态
        await _dbContext.SaveChangesAsync();

        return machines;
    }

    /// <summary>
    /// 获取机器详情
    /// </summary>
    public async Task<Machine?> GetMachineAsync(string machineKey)
    {
        return await _dbContext.Machines
            .FirstOrDefaultAsync(m => m.MachineKey == machineKey);
    }

    /// <summary>
    /// 获取机器最新采集数据
    /// </summary>
    public async Task<MachineMetric?> GetLatestMetricAsync(string machineKey)
    {
        return await _dbContext.MachineMetrics
            .Where(m => m.MachineKey == machineKey)
            .OrderByDescending(m => m.CreateTime)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// 获取机器趋势数据
    /// </summary>
    public async Task<List<MachineMetric>> GetTrendDataAsync(string machineKey, DateTime start, DateTime end)
    {
        return await _dbContext.MachineMetrics
            .Where(m => m.MachineKey == machineKey && m.CreateTime >= start && m.CreateTime <= end)
            .OrderBy(m => m.CreateTime)
            .ToListAsync();
    }

    /// <summary>
    /// 获取机器异常记录
    /// </summary>
    public async Task<List<MachineException>> GetExceptionsAsync(string machineKey, int count = 50)
    {
        return await _dbContext.MachineExceptions
            .Where(e => e.MachineKey == machineKey)
            .OrderByDescending(e => e.Time)
            .Take(count)
            .ToListAsync();
    }

    /// <summary>
    /// 接收机器监控配置
    /// </summary>
    public async Task ReceiveConfigAsync(string machineKey, string configJson)
    {
        await UpdateMachineAsync(machineKey, null);

        var config = await _dbContext.MachineConfigs
            .FirstOrDefaultAsync(c => c.MachineKey == machineKey);

        if (config == null)
        {
            config = new MachineConfig
            {
                MachineKey = machineKey,
                ConfigJson = configJson,
                UpdateTime = DateTime.Now
            };
            _dbContext.MachineConfigs.Add(config);
        }
        else
        {
            config.ConfigJson = configJson;
            config.UpdateTime = DateTime.Now;
        }

        await _dbContext.SaveChangesAsync();
        _logger.LogInformation("收到机器配置: {Key}", machineKey);
    }

    /// <summary>
    /// 获取机器监控配置
    /// </summary>
    public async Task<MachineConfig?> GetConfigAsync(string machineKey)
    {
        return await _dbContext.MachineConfigs
            .FirstOrDefaultAsync(c => c.MachineKey == machineKey);
    }

    /// <summary>
    /// 获取网络检测结果（分页，可按状态过滤）
    /// </summary>
    public async Task<(List<NetworkCheckResult> Items, int Total)> GetNetworkCheckResultsAsync(string machineKey, int count = 20, int skip = 0, int? status = null)
    {
        var query = _dbContext.NetworkCheckResults
            .Where(r => r.MachineKey == machineKey)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);

        query = query.OrderByDescending(r => r.CreateTime);

        var total = await query.CountAsync();
        var items = await query.Skip(skip).Take(count).ToListAsync();
        return (items, total);
    }

    /// <summary>
    /// 获取数据库检测结果（分页，可按状态过滤）
    /// </summary>
    public async Task<(List<DatabaseCheckResult> Items, int Total)> GetDatabaseCheckResultsAsync(string machineKey, int count = 20, int skip = 0, int? status = null)
    {
        var query = _dbContext.DatabaseCheckResults
            .Where(r => r.MachineKey == machineKey)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);

        query = query.OrderByDescending(r => r.CreateTime);

        var total = await query.CountAsync();
        var items = await query.Skip(skip).Take(count).ToListAsync();
        return (items, total);
    }
}
