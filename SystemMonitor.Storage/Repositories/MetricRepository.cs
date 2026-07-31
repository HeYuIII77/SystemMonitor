using Microsoft.EntityFrameworkCore;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Storage.Repositories;

/// <summary>
/// 采集数据仓库实现
/// </summary>
public class MetricRepository : IMetricRepository
{
    private readonly MonitorDbContext _context;

    public MetricRepository(MonitorDbContext context)
    {
        _context = context;
    }

    /// <summary>添加采集数据</summary>
    public async Task AddAsync(SystemMetric metric)
    {
        _context.SystemMetrics.Add(metric);
        await _context.SaveChangesAsync();
    }

    /// <summary>批量添加采集数据</summary>
    public async Task AddRangeAsync(IEnumerable<SystemMetric> metrics)
    {
        _context.SystemMetrics.AddRange(metrics);
        await _context.SaveChangesAsync();
    }

    /// <summary>获取指定时间范围内的数据</summary>
    public async Task<List<SystemMetric>> GetByTimeRangeAsync(DateTime start, DateTime end)
    {
        return await _context.SystemMetrics
            .Where(m => m.CreateTime >= start && m.CreateTime <= end)
            .OrderBy(m => m.CreateTime)
            .ToListAsync();
    }

    /// <summary>获取最新 N 条数据</summary>
    public async Task<List<SystemMetric>> GetLatestAsync(int count = 100)
    {
        return await _context.SystemMetrics
            .OrderByDescending(m => m.CreateTime)
            .Take(count)
            .ToListAsync();
    }

    /// <summary>删除指定时间之前的数据</summary>
    public async Task<int> DeleteBeforeAsync(DateTime cutoff)
    {
        return await _context.SystemMetrics
            .Where(m => m.CreateTime < cutoff)
            .ExecuteDeleteAsync();
    }

    /// <summary>添加异常记录</summary>
    public async Task AddExceptionAsync(ExceptionLog log)
    {
        _context.ExceptionLogs.Add(log);
        await _context.SaveChangesAsync();
    }

    /// <summary>获取异常记录</summary>
    public async Task<List<ExceptionLog>> GetExceptionsAsync(DateTime? start = null, DateTime? end = null, int count = 100)
    {
        var query = _context.ExceptionLogs.AsQueryable();

        if (start.HasValue)
            query = query.Where(e => e.Time >= start.Value);
        if (end.HasValue)
            query = query.Where(e => e.Time <= end.Value);

        return await query
            .OrderByDescending(e => e.Time)
            .Take(count)
            .ToListAsync();
    }

    /// <summary>删除指定时间之前的异常记录</summary>
    public async Task<int> DeleteExceptionsBeforeAsync(DateTime cutoff)
    {
        return await _context.ExceptionLogs
            .Where(e => e.Time < cutoff)
            .ExecuteDeleteAsync();
    }

    /// <summary>添加网络检测记录</summary>
    public async Task AddNetworkCheckAsync(NetworkCheckLog log)
    {
        _context.NetworkCheckLogs.Add(log);
        await _context.SaveChangesAsync();
    }

    /// <summary>添加数据库检测记录</summary>
    public async Task AddDatabaseCheckAsync(DatabaseCheckLog log)
    {
        _context.DatabaseCheckLogs.Add(log);
        await _context.SaveChangesAsync();
    }

    /// <summary>删除指定时间之前的网络检测记录</summary>
    public async Task<int> DeleteNetworkChecksBeforeAsync(DateTime cutoff)
    {
        return await _context.NetworkCheckLogs
            .Where(n => n.CreateTime < cutoff)
            .ExecuteDeleteAsync();
    }

    /// <summary>删除指定时间之前的数据库检测记录</summary>
    public async Task<int> DeleteDatabaseChecksBeforeAsync(DateTime cutoff)
    {
        return await _context.DatabaseCheckLogs
            .Where(d => d.CreateTime < cutoff)
            .ExecuteDeleteAsync();
    }

    /// <summary>获取配置</summary>
    public async Task<string?> GetSettingAsync(string key)
    {
        var setting = await _context.AppSettings
            .FirstOrDefaultAsync(s => s.Key == key);
        return setting?.Value;
    }

    /// <summary>设置配置</summary>
    public async Task SetSettingAsync(string key, string value, string? description = null)
    {
        var setting = await _context.AppSettings
            .FirstOrDefaultAsync(s => s.Key == key);

        if (setting == null)
        {
            setting = new AppSetting
            {
                Key = key,
                Value = value,
                Description = description
            };
            _context.AppSettings.Add(setting);
        }
        else
        {
            setting.Value = value;
            if (description != null)
                setting.Description = description;
        }

        await _context.SaveChangesAsync();
    }
}
