namespace SystemMonitor.Core.Models;

/// <summary>
/// 应用配置项
/// </summary>
public class AppSetting
{
    /// <summary>主键</summary>
    public long Id { get; set; }

    /// <summary>配置键</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>配置值</summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>配置说明</summary>
    public string? Description { get; set; }
}
