using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SystemMonitor.Core.Collectors;
using SystemMonitor.Core.Helpers;
using SystemMonitor.Core.Models;
using SystemMonitor.Storage;
using SystemMonitor.Storage.Repositories;

namespace SystemMonitor.Service;

/// <summary>
/// 监控服务主类
/// </summary>
public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly MonitorDbContext _dbContext;
    private readonly IMetricRepository _repository;
    private readonly CleanupService _cleanupService;

    // 采集器
    private readonly CpuCollector _cpuCollector;
    private readonly MemoryCollector _memoryCollector;
    private readonly GpuCollector _gpuCollector;
    private readonly DiskCollector _diskCollector;
    private readonly NetworkCollector _networkCollector;
    private readonly DatabaseCollector _databaseCollector;

    // 配置
    private MonitorConfig _config;

    // 异常跟踪（用于持续超阈值判断）
    private DateTime? _cpuHighStart;
    private DateTime? _memoryHighStart;
    private bool _cpuAlertTriggered;
    private bool _memoryAlertTriggered;

    // 上次清理时间
    private DateTime _lastCleanupTime = DateTime.MinValue;

    public Worker(
        ILogger<Worker> logger,
        MonitorDbContext dbContext,
        IMetricRepository repository,
        CleanupService cleanupService)
    {
        _logger = logger;
        _dbContext = dbContext;
        _repository = repository;
        _cleanupService = cleanupService;

        _cpuCollector = new CpuCollector();
        _memoryCollector = new MemoryCollector();
        _gpuCollector = new GpuCollector();
        _diskCollector = new DiskCollector();
        _networkCollector = new NetworkCollector();
        _databaseCollector = new DatabaseCollector();

        _config = new MonitorConfig();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("监控服务启动中...");

        // 初始化数据库
        _dbContext.Initialize();

        // 加载配置
        await LoadConfigAsync();

        // 应用配置
        ApplyConfig();

        _logger.LogInformation("监控服务已启动 - 机器名: {MachineName}", _config.MachineName);
        _logger.LogInformation("总端地址: {Server}, 上报开关: {EnablePush}", _config.ServerAddress, _config.EnablePush);

        // 设置进程为低优先级，减少对业务程序的影响
        Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal;

        // 启动时上报配置到总端
        if (_config.EnablePush)
        {
            _ = Task.Run(() => PushConfigToServerAsync(), stoppingToken);
        }

        // 启动网络检测后台任务
        var networkTask = RunNetworkCheckLoopAsync(stoppingToken);

        // 启动数据库检测后台任务
        var databaseTask = RunDatabaseCheckLoopAsync(stoppingToken);

        // 启动离线补传后台任务
        var syncTask = RunOfflineSyncLoopAsync(stoppingToken);

        // 主采集循环
        await RunMainCollectLoopAsync(stoppingToken);

        // 等待后台任务完成
        await Task.WhenAll(networkTask, databaseTask, syncTask);
    }

    /// <summary>
    /// 主采集循环（CPU、内存、GPU、硬盘）
    /// </summary>
    private async Task RunMainCollectLoopAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var stopwatch = Stopwatch.StartNew();

                // 创建采集数据对象
                var metric = new SystemMetric
                {
                    CreateTime = DateTime.Now
                };

                // 执行采集
                if (_cpuCollector.IsEnabled)
                    await _cpuCollector.CollectAsync(metric);

                if (_memoryCollector.IsEnabled)
                    await _memoryCollector.CollectAsync(metric);

                if (_gpuCollector.IsEnabled)
                    await _gpuCollector.CollectAsync(metric);

                if (_diskCollector.IsEnabled)
                    await _diskCollector.CollectAsync(metric);

                stopwatch.Stop();

                // 保存到本地数据库
                await _repository.AddAsync(metric);

                // 推送到总端
                if (_config.EnablePush)
                {
                    _ = Task.Run(() => PushToServerAsync(metric), stoppingToken);
                }

                // 检查异常
                await CheckExceptionAsync(metric);

                // 执行数据清理（每天凌晨2点）
                await CheckAndRunCleanupAsync();

                _logger.LogDebug("采集完成，耗时 {Elapsed}ms", stopwatch.ElapsedMilliseconds);

                // 等待下次采集
                await Task.Delay(TimeSpan.FromSeconds(_config.CollectIntervalSeconds), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "采集异常");
                await Task.Delay(5000, stoppingToken); // 异常后等待 5 秒再重试
            }
        }
    }

    /// <summary>
    /// 网络检测循环
    /// </summary>
    private async Task RunNetworkCheckLoopAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (_config.NetworkCheck.Enabled && _config.NetworkCheck.Targets.Count > 0)
                {
                    foreach (var target in _config.NetworkCheck.Targets)
                    {
                        if (stoppingToken.IsCancellationRequested) break;

                        var log = await _networkCollector.CheckAsync(target);
                        await _repository.AddNetworkCheckAsync(log);

                        if (log.Status == 0)
                        {
                            _logger.LogWarning("网络检测失败: {Name} ({Ip}:{Port}) - {Error}",
                                log.Name, log.Ip, log.Port, log.ErrorMessage);
                        }

                        // 推送检测结果到总端
                        if (_config.EnablePush)
                        {
                            _ = Task.Run(() => PushNetworkToServerAsync(log), stoppingToken);
                        }
                    }
                }

                // 等待下次检测
                var interval = _config.NetworkCheck.Targets.FirstOrDefault()?.IntervalSeconds ?? 10;
                await Task.Delay(TimeSpan.FromSeconds(interval), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "网络检测异常");
                await Task.Delay(5000, stoppingToken);
            }
        }
    }

    /// <summary>
    /// 数据库检测循环
    /// </summary>
    private async Task RunDatabaseCheckLoopAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (_config.DatabaseCheck.Enabled && _config.DatabaseCheck.Targets.Count > 0)
                {
                    foreach (var target in _config.DatabaseCheck.Targets)
                    {
                        if (stoppingToken.IsCancellationRequested) break;

                        // 解密密码
                        var decryptedTarget = new DatabaseTarget
                        {
                            Name = target.Name,
                            DatabaseType = target.DatabaseType,
                            Server = target.Server,
                            Port = target.Port,
                            Username = target.Username,
                            Password = CryptoHelper.Decrypt(target.Password),
                            CheckMode = target.CheckMode,
                            IntervalSeconds = target.IntervalSeconds
                        };

                        var log = await _databaseCollector.CheckAsync(decryptedTarget);
                        await _repository.AddDatabaseCheckAsync(log);

                        if (log.Status == 0)
                        {
                            _logger.LogWarning("数据库检测失败: {Name} ({Server}) - {Error}",
                                log.Name, log.Server, log.ErrorMessage);
                        }

                        // 推送检测结果到总端
                        if (_config.EnablePush)
                        {
                            _ = Task.Run(() => PushDatabaseToServerAsync(log), stoppingToken);
                        }
                    }
                }

                // 等待下次检测
                var interval = _config.DatabaseCheck.Targets.FirstOrDefault()?.IntervalSeconds ?? 10;
                await Task.Delay(TimeSpan.FromSeconds(interval), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "数据库检测异常");
                await Task.Delay(5000, stoppingToken);
            }
        }
    }

    /// <summary>
    /// 离线补传循环
    /// </summary>
    private async Task RunOfflineSyncLoopAsync(CancellationToken stoppingToken)
    {
        // 启动时先执行一次补传
        await SyncOfflineDataAsync();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // 每 5 分钟检查一次是否需要补传
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                await SyncOfflineDataAsync();
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "离线补传异常");
                await Task.Delay(60000, stoppingToken);
            }
        }
    }

    /// <summary>
    /// 检查异常条件
    /// </summary>
    private async Task CheckExceptionAsync(SystemMetric metric)
    {
        // 检查 CPU 异常
        if (_cpuCollector.IsEnabled && metric.CpuUsage.HasValue)
        {
            if (metric.CpuUsage.Value >= _config.Cpu.Threshold)
            {
                if (_cpuHighStart == null)
                    _cpuHighStart = DateTime.Now;

                var duration = (DateTime.Now - _cpuHighStart.Value).TotalSeconds;
                if (duration >= _config.Cpu.DurationSeconds && !_cpuAlertTriggered)
                {
                    _cpuAlertTriggered = true;
                    await TriggerExceptionAsync("CPU", "Error",
                        $"CPU 使用率持续超过 {_config.Cpu.Threshold}%，持续时间 {duration:F0} 秒，当前 {metric.CpuUsage:F1}%");
                }
            }
            else
            {
                _cpuHighStart = null;
                _cpuAlertTriggered = false;
            }
        }

        // 检查内存异常
        if (_memoryCollector.IsEnabled && metric.MemoryUsage.HasValue)
        {
            if (metric.MemoryUsage.Value >= _config.Memory.Threshold)
            {
                if (_memoryHighStart == null)
                    _memoryHighStart = DateTime.Now;

                var duration = (DateTime.Now - _memoryHighStart.Value).TotalSeconds;
                if (duration >= _config.Memory.DurationSeconds && !_memoryAlertTriggered)
                {
                    _memoryAlertTriggered = true;
                    await TriggerExceptionAsync("Memory", "Error",
                        $"内存使用率持续超过 {_config.Memory.Threshold}%，持续时间 {duration:F0} 秒，当前 {metric.MemoryUsage:F1}%");
                }
            }
            else
            {
                _memoryHighStart = null;
                _memoryAlertTriggered = false;
            }
        }
    }

    /// <summary>
    /// 触发异常记录
    /// </summary>
    private async Task TriggerExceptionAsync(string type, string level, string description)
    {
        _logger.LogWarning("触发异常: {Type} - {Description}", type, description);

        // 创建快照
        var snapshotPath = SnapshotHelper.CreateSnapshot(type, description);

        // 保存异常记录
        var exceptionLog = new ExceptionLog
        {
            Time = DateTime.Now,
            Type = type,
            Level = level,
            Description = description,
            SnapshotPath = snapshotPath
        };

        await _repository.AddExceptionAsync(exceptionLog);

        // 推送异常到总端
        if (_config.EnablePush)
        {
            _ = Task.Run(() => PushExceptionToServerAsync(exceptionLog));
        }
    }

    /// <summary>
    /// 推送采集数据到总端
    /// </summary>
    private async Task PushToServerAsync(SystemMetric metric)
    {
        try
        {
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(5);

            var payload = new
            {
                machineKey = GetMachineKey(),
                machineName = _config.MachineName,
                timestamp = metric.CreateTime,
                metrics = new
                {
                    cpuUsage = metric.CpuUsage,
                    cpuTemperature = metric.CpuTemperature,
                    memoryUsage = metric.MemoryUsage,
                    memoryUsedGB = metric.MemoryUsedGB,
                    memoryTotalGB = metric.MemoryTotalGB,
                    gpuUsage = metric.GpuUsage,
                    gpuTemperature = metric.GpuTemperature,
                    diskUsage = metric.DiskUsage
                }
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var url = $"{_config.ServerAddress}/api/report/metrics";
            _logger.LogInformation("推送数据到: {Url}", url);
            _logger.LogInformation("推送内容: {Json}", json);

            var response = await client.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("推送成功");
            }
            else
            {
                _logger.LogWarning("推送失败: {StatusCode} - {Reason}", response.StatusCode, response.ReasonPhrase);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "推送数据到总端失败: {Error}", ex.Message);
        }
    }

    /// <summary>
    /// 推送异常到总端
    /// </summary>
    private async Task PushExceptionToServerAsync(ExceptionLog log)
    {
        try
        {
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(5);

            var payload = new
            {
                machineKey = GetMachineKey(),
                timestamp = log.Time,
                type = log.Type,
                level = log.Level,
                description = log.Description
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{_config.ServerAddress}/api/report/exceptions", content);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogDebug("推送异常到总端失败: {Error}", ex.Message);
        }
    }

    /// <summary>
    /// 推送数据库检测结果到总端
    /// </summary>
    private async Task PushDatabaseToServerAsync(DatabaseCheckLog log)
    {
        try
        {
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(5);

            var payload = new
            {
                machineKey = GetMachineKey(),
                data = new
                {
                    databaseType = log.DatabaseType,
                    name = log.Name,
                    server = log.Server,
                    status = log.Status,
                    delay = log.Delay,
                    errorMessage = log.ErrorMessage
                }
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{_config.ServerAddress}/api/report/database", content);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogDebug("推送数据库检测结果到总端失败: {Error}", ex.Message);
        }
    }

    /// <summary>
    /// 推送网络检测结果到总端
    /// </summary>
    private async Task PushNetworkToServerAsync(NetworkCheckLog log)
    {
        try
        {
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(5);

            var payload = new
            {
                machineKey = GetMachineKey(),
                data = new
                {
                    name = log.Name,
                    ip = log.Ip,
                    port = log.Port,
                    status = log.Status,
                    delay = log.Delay
                }
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{_config.ServerAddress}/api/report/network", content);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogDebug("推送网络检测结果到总端失败: {Error}", ex.Message);
        }
    }

    /// <summary>
    /// 推送监控配置到总端（启动时调用一次）
    /// </summary>
    private async Task PushConfigToServerAsync()
    {
        try
        {
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(5);

            // 构造配置摘要（不包含密码等敏感信息）
            var configSummary = new
            {
                machineName = _config.MachineName,
                collectInterval = _config.CollectIntervalSeconds,
                cpuEnabled = _config.Cpu.Enabled,
                cpuThreshold = _config.Cpu.Threshold,
                memoryEnabled = _config.Memory.Enabled,
                memoryThreshold = _config.Memory.Threshold,
                gpuEnabled = _config.Gpu.Enabled,
                diskEnabled = _config.Disk.Enabled,
                networkCheckEnabled = _config.NetworkCheck.Enabled,
                networkTargets = _config.NetworkCheck.Targets.Select(t => new
                {
                    name = t.Name,
                    ip = t.Ip,
                    port = t.Port,
                    interval = t.IntervalSeconds
                }).ToList(),
                databaseCheckEnabled = _config.DatabaseCheck.Enabled,
                databaseTargets = _config.DatabaseCheck.Targets.Select(t => new
                {
                    name = t.Name,
                    databaseType = t.DatabaseType,
                    server = t.Server,
                    port = t.Port,
                    checkMode = t.CheckMode,
                    interval = t.IntervalSeconds
                }).ToList()
            };

            var payload = new
            {
                machineKey = GetMachineKey(),
                configJson = JsonSerializer.Serialize(configSummary)
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            _logger.LogInformation("推送配置到总端...");
            var response = await client.PostAsync($"{_config.ServerAddress}/api/report/config", content);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("配置推送成功");
            }
            else
            {
                _logger.LogWarning("配置推送失败: {StatusCode}", response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("推送配置到总端失败: {Error}", ex.Message);
        }
    }

    /// <summary>
    /// 加载配置
    /// </summary>
    private async Task LoadConfigAsync()
    {
        try
        {
            var configJson = await _repository.GetSettingAsync("MonitorConfig");
            if (!string.IsNullOrEmpty(configJson))
            {
                _config = JsonSerializer.Deserialize<MonitorConfig>(configJson) ?? new MonitorConfig();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "加载配置失败，使用默认配置");
            _config = new MonitorConfig();
        }
    }

    /// <summary>
    /// 应用配置到采集器
    /// </summary>
    private void ApplyConfig()
    {
        _cpuCollector.IsEnabled = _config.Cpu.Enabled;
        _memoryCollector.IsEnabled = _config.Memory.Enabled;
        _gpuCollector.IsEnabled = _config.Gpu.Enabled;
        _diskCollector.IsEnabled = _config.Disk.Enabled;
        _diskCollector.Drives = _config.Disk.Drives;

        // 设置清理参数
        _cleanupService.NormalDataRetentionDays = _config.NormalDataRetentionDays;
        _cleanupService.ExceptionDataRetentionDays = _config.ExceptionDataRetentionDays;
    }

    /// <summary>
    /// 检查并执行数据清理
    /// </summary>
    private async Task CheckAndRunCleanupAsync()
    {
        var now = DateTime.Now;
        // 每天凌晨 2 点执行清理
        if (now.Hour == 2 && (now - _lastCleanupTime).TotalHours >= 24)
        {
            _lastCleanupTime = now;
            await _cleanupService.ExecuteAsync();
        }
    }

    /// <summary>
    /// 获取机器唯一标识
    /// </summary>
    private string GetMachineKey()
    {
        return $"{Environment.MachineName}-{Environment.UserName}";
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("监控服务正在停止...");
        await base.StopAsync(cancellationToken);
    }

    /// <summary>
    /// 检查总端是否在线
    /// </summary>
    private async Task<bool> IsServerOnlineAsync()
    {
        try
        {
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(3);
            var response = await client.GetAsync($"{_config.ServerAddress}/api/health");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 补传离线期间的数据
    /// </summary>
    private async Task SyncOfflineDataAsync()
    {
        if (!_config.EnablePush) return;

        try
        {
            // 检查总端是否在线
            if (!await IsServerOnlineAsync()) return;

            _logger.LogInformation("开始补传离线数据...");

            // 获取最近 1 小时内未推送的数据（通过检查本地数据库）
            var oneHourAgo = DateTime.Now.AddHours(-1);
            var metrics = await _repository.GetByTimeRangeAsync(oneHourAgo, DateTime.Now);

            if (metrics.Count == 0)
            {
                _logger.LogInformation("没有需要补传的数据");
                return;
            }

            // 批量推送
            var successCount = 0;
            var failCount = 0;

            foreach (var metric in metrics)
            {
                try
                {
                    await PushToServerAsync(metric);
                    successCount++;
                }
                catch
                {
                    failCount++;
                }
            }

            _logger.LogInformation("离线数据补传完成: 成功 {Success} 条，失败 {Fail} 条", successCount, failCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "补传离线数据失败");
        }
    }
}
