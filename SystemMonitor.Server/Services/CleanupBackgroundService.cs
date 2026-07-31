using Microsoft.EntityFrameworkCore;
using SystemMonitor.Server.Storage;

namespace SystemMonitor.Server.Services;

/// <summary>
/// 后台数据清理服务
/// </summary>
public class CleanupBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<CleanupBackgroundService> _logger;

    // 正常数据保留天数
    private const int NormalDataRetentionDays = 3;

    // 异常数据保留天数
    private const int ExceptionDataRetentionDays = 15;

    public CleanupBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<CleanupBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("数据清理服务已启动");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // 计算下次执行时间（凌晨 2 点）
                var now = DateTime.Now;
                var nextRun = now.Date.AddDays(1).AddHours(2);
                if (now.Hour < 2)
                    nextRun = now.Date.AddHours(2);

                var delay = nextRun - now;
                await Task.Delay(delay, stoppingToken);

                await CleanupAsync();
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "数据清理异常");
                await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
            }
        }
    }

    /// <summary>
    /// 执行数据清理
    /// </summary>
    private async Task CleanupAsync()
    {
        _logger.LogInformation("开始执行数据清理...");

        using var scope = _scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ServerDbContext>();

        var now = DateTime.Now;

        // 清理正常采集数据
        var metricCutoff = now.AddDays(-NormalDataRetentionDays);
        var deletedMetrics = await dbContext.MachineMetrics
            .Where(m => m.CreateTime < metricCutoff)
            .ExecuteDeleteAsync();
        _logger.LogInformation("已清理 {Count} 条采集数据", deletedMetrics);

        // 清理网络检测记录
        var deletedNetwork = await dbContext.NetworkCheckResults
            .Where(n => n.CreateTime < metricCutoff)
            .ExecuteDeleteAsync();
        _logger.LogInformation("已清理 {Count} 条网络检测记录", deletedNetwork);

        // 清理数据库检测记录
        var deletedDb = await dbContext.DatabaseCheckResults
            .Where(d => d.CreateTime < metricCutoff)
            .ExecuteDeleteAsync();
        _logger.LogInformation("已清理 {Count} 条数据库检测记录", deletedDb);

        // 清理异常记录
        var exceptionCutoff = now.AddDays(-ExceptionDataRetentionDays);
        var deletedExceptions = await dbContext.MachineExceptions
            .Where(e => e.Time < exceptionCutoff)
            .ExecuteDeleteAsync();
        _logger.LogInformation("已清理 {Count} 条异常记录", deletedExceptions);

        // 更新离线机器状态
        var offlineCutoff = now.AddMinutes(5);
        var offlineMachines = await dbContext.Machines
            .Where(m => m.Status == 1 && m.LastReportTime < offlineCutoff)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.Status, 0));
        _logger.LogInformation("已标记 {Count} 台机器为离线", offlineMachines);

        _logger.LogInformation("数据清理完成");
    }
}
