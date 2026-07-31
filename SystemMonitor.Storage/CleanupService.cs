using Microsoft.Extensions.Logging;
using SystemMonitor.Core.Helpers;
using SystemMonitor.Storage.Repositories;

namespace SystemMonitor.Storage;

/// <summary>
/// 数据清理服务
/// </summary>
public class CleanupService
{
    private readonly IMetricRepository _repository;
    private readonly ILogger<CleanupService> _logger;

    /// <summary>正常数据保留天数</summary>
    public int NormalDataRetentionDays { get; set; } = 3;

    /// <summary>异常数据保留天数</summary>
    public int ExceptionDataRetentionDays { get; set; } = 15;

    public CleanupService(IMetricRepository repository, ILogger<CleanupService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    /// <summary>
    /// 执行数据清理
    /// </summary>
    public async Task ExecuteAsync()
    {
        _logger.LogInformation("开始执行数据清理...");

        try
        {
            // 清理正常采集数据
            var metricCutoff = DateTime.Now.AddDays(-NormalDataRetentionDays);
            var deletedMetrics = await _repository.DeleteBeforeAsync(metricCutoff);
            _logger.LogInformation("已清理 {Count} 条采集数据（{Date} 之前）", deletedMetrics, metricCutoff);

            // 清理网络检测记录
            var deletedNetwork = await _repository.DeleteNetworkChecksBeforeAsync(metricCutoff);
            _logger.LogInformation("已清理 {Count} 条网络检测记录", deletedNetwork);

            // 清理数据库检测记录
            var deletedDb = await _repository.DeleteDatabaseChecksBeforeAsync(metricCutoff);
            _logger.LogInformation("已清理 {Count} 条数据库检测记录", deletedDb);

            // 清理异常记录
            var exceptionCutoff = DateTime.Now.AddDays(-ExceptionDataRetentionDays);
            var deletedExceptions = await _repository.DeleteExceptionsBeforeAsync(exceptionCutoff);
            _logger.LogInformation("已清理 {Count} 条异常记录（{Date} 之前）", deletedExceptions, exceptionCutoff);

            // 清理过期快照文件
            SnapshotHelper.CleanupOldSnapshots(ExceptionDataRetentionDays);
            _logger.LogInformation("已清理过期快照文件");

            _logger.LogInformation("数据清理完成");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "数据清理失败");
        }
    }
}
