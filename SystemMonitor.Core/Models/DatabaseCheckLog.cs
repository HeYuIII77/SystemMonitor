namespace SystemMonitor.Core.Models;

/// <summary>
/// 数据库健康检测记录
/// </summary>
public class DatabaseCheckLog
{
    /// <summary>主键</summary>
    public long Id { get; set; }

    /// <summary>数据库类型 (SQL Server/MySQL/Oracle)</summary>
    public string DatabaseType { get; set; } = string.Empty;

    /// <summary>检测目标名称</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>服务器地址:端口</summary>
    public string Server { get; set; } = string.Empty;

    /// <summary>状态 (0=失败, 1=成功)</summary>
    public int Status { get; set; }

    /// <summary>连接耗时 (ms)</summary>
    public int Delay { get; set; }

    /// <summary>错误信息（失败时）</summary>
    public string? ErrorMessage { get; set; }

    /// <summary>检测时间</summary>
    public DateTime CreateTime { get; set; } = DateTime.Now;
}
