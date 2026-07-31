using SystemMonitor.Core.Models;

namespace SystemMonitor.Storage.Repositories;

/// <summary>
/// 采集数据仓库接口
/// </summary>
public interface IMetricRepository
{
    /// <summary>添加采集数据</summary>
    Task AddAsync(SystemMetric metric);

    /// <summary>批量添加采集数据</summary>
    Task AddRangeAsync(IEnumerable<SystemMetric> metrics);

    /// <summary>获取指定时间范围内的数据</summary>
    Task<List<SystemMetric>> GetByTimeRangeAsync(DateTime start, DateTime end);

    /// <summary>获取最新 N 条数据</summary>
    Task<List<SystemMetric>> GetLatestAsync(int count = 100);

    /// <summary>删除指定时间之前的数据</summary>
    Task<int> DeleteBeforeAsync(DateTime cutoff);

    /// <summary>添加异常记录</summary>
    Task AddExceptionAsync(ExceptionLog log);

    /// <summary>获取异常记录</summary>
    Task<List<ExceptionLog>> GetExceptionsAsync(DateTime? start = null, DateTime? end = null, int count = 100);

    /// <summary>删除指定时间之前的异常记录</summary>
    Task<int> DeleteExceptionsBeforeAsync(DateTime cutoff);

    /// <summary>添加网络检测记录</summary>
    Task AddNetworkCheckAsync(NetworkCheckLog log);

    /// <summary>添加数据库检测记录</summary>
    Task AddDatabaseCheckAsync(DatabaseCheckLog log);

    /// <summary>删除指定时间之前的网络检测记录</summary>
    Task<int> DeleteNetworkChecksBeforeAsync(DateTime cutoff);

    /// <summary>删除指定时间之前的数据库检测记录</summary>
    Task<int> DeleteDatabaseChecksBeforeAsync(DateTime cutoff);

    /// <summary>获取配置</summary>
    Task<string?> GetSettingAsync(string key);

    /// <summary>设置配置</summary>
    Task SetSettingAsync(string key, string value, string? description = null);
}
