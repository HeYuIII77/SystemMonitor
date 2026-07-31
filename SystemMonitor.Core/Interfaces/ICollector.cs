using SystemMonitor.Core.Models;

namespace SystemMonitor.Core.Interfaces;

/// <summary>
/// 采集器接口
/// </summary>
public interface ICollector
{
    /// <summary>
    /// 采集器名称
    /// </summary>
    string Name { get; }

    /// <summary>
    /// 是否启用
    /// </summary>
    bool IsEnabled { get; set; }

    /// <summary>
    /// 执行采集，将结果填充到 metric 对象中
    /// </summary>
    Task CollectAsync(SystemMetric metric);
}
