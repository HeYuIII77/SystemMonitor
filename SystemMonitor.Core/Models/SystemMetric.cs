namespace SystemMonitor.Core.Models;

/// <summary>
/// 系统性能采集数据
/// </summary>
public class SystemMetric
{
    /// <summary>主键</summary>
    public long Id { get; set; }

    /// <summary>采集时间</summary>
    public DateTime CreateTime { get; set; } = DateTime.Now;

    // ========== CPU ==========
    /// <summary>CPU 使用率 (%)</summary>
    public float? CpuUsage { get; set; }

    /// <summary>CPU 温度 (℃)</summary>
    public float? CpuTemperature { get; set; }

    /// <summary>最高占用进程名</summary>
    public string? TopCpuProcessName { get; set; }

    /// <summary>最高占用进程 CPU 使用率</summary>
    public float? TopCpuProcessUsage { get; set; }

    // ========== 内存 ==========
    /// <summary>内存使用率 (%)</summary>
    public float? MemoryUsage { get; set; }

    /// <summary>已用内存 (GB)</summary>
    public float? MemoryUsedGB { get; set; }

    /// <summary>总内存 (GB)</summary>
    public float? MemoryTotalGB { get; set; }

    // ========== GPU ==========
    /// <summary>GPU 使用率 (%)</summary>
    public float? GpuUsage { get; set; }

    /// <summary>GPU 温度 (℃)</summary>
    public float? GpuTemperature { get; set; }

    /// <summary>显存使用率 (%)</summary>
    public float? GpuMemoryUsage { get; set; }

    // ========== 硬盘 ==========
    /// <summary>硬盘使用率 (%)</summary>
    public float? DiskUsage { get; set; }

    /// <summary>硬盘温度 (℃)</summary>
    public float? DiskTemperature { get; set; }

    /// <summary>监控的磁盘分区</summary>
    public string? DiskLetter { get; set; }
}
