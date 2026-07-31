using Microsoft.AspNetCore.Mvc;
using SystemMonitor.Server.Services;

namespace SystemMonitor.Server.Controllers;

/// <summary>
/// 机器数据查询接口
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MachinesController : ControllerBase
{
    private readonly DataReceiveService _receiveService;
    private readonly ILogger<MachinesController> _logger;

    public MachinesController(DataReceiveService receiveService, ILogger<MachinesController> logger)
    {
        _receiveService = receiveService;
        _logger = logger;
    }

    /// <summary>
    /// 获取所有机器列表
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetMachines()
    {
        try
        {
            var machines = await _receiveService.GetMachinesAsync();
            return Ok(machines.Select(m => new
            {
                machineKey = m.MachineKey,
                machineName = m.MachineName,
                ipAddress = m.IpAddress,
                lastReportTime = m.LastReportTime,
                status = m.Status,
                registerTime = m.RegisterTime
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取机器列表失败");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// 获取机器详情
    /// </summary>
    [HttpGet("{machineKey}")]
    public async Task<IActionResult> GetMachine(string machineKey)
    {
        try
        {
            var machine = await _receiveService.GetMachineAsync(machineKey);
            if (machine == null)
                return NotFound(new { error = "机器不存在" });

            var latestMetric = await _receiveService.GetLatestMetricAsync(machineKey);

            return Ok(new
            {
                machine = new
                {
                    machineKey = machine.MachineKey,
                    machineName = machine.MachineName,
                    ipAddress = machine.IpAddress,
                    lastReportTime = machine.LastReportTime,
                    status = machine.Status,
                    registerTime = machine.RegisterTime
                },
                latestMetric = latestMetric != null ? new
                {
                    createTime = latestMetric.CreateTime,
                    cpuUsage = latestMetric.CpuUsage,
                    cpuTemperature = latestMetric.CpuTemperature,
                    memoryUsage = latestMetric.MemoryUsage,
                    memoryUsedGB = latestMetric.MemoryUsedGB,
                    memoryTotalGB = latestMetric.MemoryTotalGB,
                    gpuUsage = latestMetric.GpuUsage,
                    gpuTemperature = latestMetric.GpuTemperature,
                    diskUsage = latestMetric.DiskUsage
                } : null
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取机器详情失败");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// 获取机器趋势数据
    /// </summary>
    [HttpGet("{machineKey}/trends")]
    public async Task<IActionResult> GetTrends(string machineKey, [FromQuery] int hours = 1)
    {
        try
        {
            var start = DateTime.Now.AddHours(-hours);
            var end = DateTime.Now;

            var trends = await _receiveService.GetTrendDataAsync(machineKey, start, end);

            return Ok(trends.Select(t => new
            {
                createTime = t.CreateTime,
                cpuUsage = t.CpuUsage,
                cpuTemperature = t.CpuTemperature,
                memoryUsage = t.MemoryUsage,
                gpuUsage = t.GpuUsage,
                diskUsage = t.DiskUsage
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取趋势数据失败");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// 获取机器异常记录
    /// </summary>
    [HttpGet("{machineKey}/exceptions")]
    public async Task<IActionResult> GetExceptions(string machineKey, [FromQuery] int count = 50)
    {
        try
        {
            var exceptions = await _receiveService.GetExceptionsAsync(machineKey, count);

            return Ok(exceptions.Select(e => new
            {
                id = e.Id,
                time = e.Time,
                type = e.Type,
                level = e.Level,
                description = e.Description
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取异常记录失败");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// 获取机器监控配置
    /// </summary>
    [HttpGet("{machineKey}/config")]
    public async Task<IActionResult> GetConfig(string machineKey)
    {
        try
        {
            var config = await _receiveService.GetConfigAsync(machineKey);
            if (config == null)
                return Ok(new { configJson = "{}", updateTime = (DateTime?)null });

            return Ok(new
            {
                configJson = config.ConfigJson,
                updateTime = config.UpdateTime
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取机器配置失败");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// 获取网络检测结果
    /// </summary>
    [HttpGet("{machineKey}/network-results")]
    public async Task<IActionResult> GetNetworkResults(string machineKey, [FromQuery] int count = 20, [FromQuery] int skip = 0, [FromQuery] int? status = null)
    {
        try
        {
            var (results, total) = await _receiveService.GetNetworkCheckResultsAsync(machineKey, count, skip, status);
            return Ok(new
            {
                items = results.Select(r => new
                {
                    name = r.Name,
                    ip = r.Ip,
                    port = r.Port,
                    status = r.Status,
                    delay = r.Delay,
                    createTime = r.CreateTime
                }),
                total
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取网络检测结果失败");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// 获取数据库检测结果
    /// </summary>
    [HttpGet("{machineKey}/database-results")]
    public async Task<IActionResult> GetDatabaseResults(string machineKey, [FromQuery] int count = 20, [FromQuery] int skip = 0, [FromQuery] int? status = null)
    {
        try
        {
            var (results, total) = await _receiveService.GetDatabaseCheckResultsAsync(machineKey, count, skip, status);
            return Ok(new
            {
                items = results.Select(r => new
                {
                    databaseType = r.DatabaseType,
                    name = r.Name,
                    server = r.Server,
                    status = r.Status,
                    delay = r.Delay,
                    errorMessage = r.ErrorMessage,
                    createTime = r.CreateTime
                }),
                total
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取数据库检测结果失败");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// 健康检查
    /// </summary>
    [HttpGet("/api/health")]
    public IActionResult HealthCheck()
    {
        return Ok(new
        {
            status = "healthy",
            timestamp = DateTime.Now
        });
    }
}
