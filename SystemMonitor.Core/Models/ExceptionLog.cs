namespace SystemMonitor.Core.Models;

/// <summary>
/// 异常记录
/// </summary>
public class ExceptionLog
{
    /// <summary>主键</summary>
    public long Id { get; set; }

    /// <summary>异常时间</summary>
    public DateTime Time { get; set; } = DateTime.Now;

    /// <summary>异常类型 (CPU/Memory/Network/Database/GPU/Disk)</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>级别 (Warning/Error)</summary>
    public string Level { get; set; } = "Warning";

    /// <summary>异常描述</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>快照文件路径（可空）</summary>
    public string? SnapshotPath { get; set; }
}
