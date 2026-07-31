namespace SystemMonitor.Core.Models;

/// <summary>
/// 进程快照（异常时记录）
/// </summary>
public class ProcessSnapshot
{
    /// <summary>快照时间</summary>
    public DateTime Time { get; set; } = DateTime.Now;

    /// <summary>异常类型</summary>
    public string ExceptionType { get; set; } = string.Empty;

    /// <summary>进程列表</summary>
    public List<ProcessInfo> Processes { get; set; } = new();
}

/// <summary>
/// 进程信息
/// </summary>
public class ProcessInfo
{
    /// <summary>进程ID</summary>
    public int Pid { get; set; }

    /// <summary>进程名</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>CPU 使用率 (%)</summary>
    public float CpuUsage { get; set; }

    /// <summary>内存使用 (MB)</summary>
    public float MemoryMB { get; set; }

    /// <summary>线程数</summary>
    public int ThreadCount { get; set; }

    /// <summary>启动时间</summary>
    public DateTime? StartTime { get; set; }
}
