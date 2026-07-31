namespace SystemMonitor.Core.Models;

/// <summary>
/// 监控配置
/// </summary>
public class MonitorConfig
{
    /// <summary>机器名称（用户手动填写）</summary>
    public string MachineName { get; set; } = Environment.MachineName;

    /// <summary>总端地址 (IP:端口)</summary>
    public string ServerAddress { get; set; } = "http://localhost:5000";

    /// <summary>是否向总端上报</summary>
    public bool EnablePush { get; set; } = true;

    /// <summary>全局采集周期（秒）</summary>
    public int CollectIntervalSeconds { get; set; } = 10;

    /// <summary>正常数据保留天数</summary>
    public int NormalDataRetentionDays { get; set; } = 3;

    /// <summary>异常数据保留天数</summary>
    public int ExceptionDataRetentionDays { get; set; } = 15;

    // ========== CPU 配置 ==========
    public CpuConfig Cpu { get; set; } = new();

    // ========== 内存配置 ==========
    public MemoryConfig Memory { get; set; } = new();

    // ========== 硬盘配置 ==========
    public DiskConfig Disk { get; set; } = new();

    // ========== GPU 配置 ==========
    public GpuConfig Gpu { get; set; } = new();

    // ========== 网络检测配置 ==========
    public NetworkCheckConfig NetworkCheck { get; set; } = new();

    // ========== 数据库检测配置 ==========
    public DatabaseCheckConfig DatabaseCheck { get; set; } = new();
}

/// <summary>
/// CPU 监控配置
/// </summary>
public class CpuConfig
{
    /// <summary>是否启用</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>高占用阈值 (%)</summary>
    public float Threshold { get; set; } = 95;

    /// <summary>持续时间（秒）</summary>
    public int DurationSeconds { get; set; } = 60;
}

/// <summary>
/// 内存监控配置
/// </summary>
public class MemoryConfig
{
    /// <summary>是否启用</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>高占用阈值 (%)</summary>
    public float Threshold { get; set; } = 90;

    /// <summary>持续时间（秒）</summary>
    public int DurationSeconds { get; set; } = 300;
}

/// <summary>
/// 硬盘监控配置
/// </summary>
public class DiskConfig
{
    /// <summary>是否启用</summary>
    public bool Enabled { get; set; } = false;

    /// <summary>监控的磁盘分区列表</summary>
    public List<string> Drives { get; set; } = new() { "C:\\" };
}

/// <summary>
/// GPU 监控配置
/// </summary>
public class GpuConfig
{
    /// <summary>是否启用</summary>
    public bool Enabled { get; set; } = false;
}

/// <summary>
/// 网络检测配置
/// </summary>
public class NetworkCheckConfig
{
    /// <summary>是否启用</summary>
    public bool Enabled { get; set; } = false;

    /// <summary>检测目标列表</summary>
    public List<NetworkTarget> Targets { get; set; } = new();
}

/// <summary>
/// 网络检测目标
/// </summary>
public class NetworkTarget
{
    /// <summary>名称</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>IP 地址</summary>
    public string Ip { get; set; } = string.Empty;

    /// <summary>端口</summary>
    public int Port { get; set; }

    /// <summary>检测周期（秒）</summary>
    public int IntervalSeconds { get; set; } = 10;
}

/// <summary>
/// 数据库检测配置
/// </summary>
public class DatabaseCheckConfig
{
    /// <summary>是否启用</summary>
    public bool Enabled { get; set; } = false;

    /// <summary>检测目标列表</summary>
    public List<DatabaseTarget> Targets { get; set; } = new();
}

/// <summary>
/// 数据库检测目标
/// </summary>
public class DatabaseTarget
{
    /// <summary>名称</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>数据库类型 (SQL Server/MySQL/Oracle)</summary>
    public string DatabaseType { get; set; } = "SQL Server";

    /// <summary>服务器地址</summary>
    public string Server { get; set; } = string.Empty;

    /// <summary>端口</summary>
    public int Port { get; set; } = 1433;

    /// <summary>账号</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>密码（加密存储）</summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>检测方式 (Port/Database)</summary>
    public string CheckMode { get; set; } = "Database";

    /// <summary>检测周期（秒）</summary>
    public int IntervalSeconds { get; set; } = 10;
}
