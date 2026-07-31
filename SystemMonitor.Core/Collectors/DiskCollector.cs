using System.Diagnostics;
using SystemMonitor.Core.Interfaces;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Core.Collectors;

/// <summary>
/// 硬盘采集器
/// </summary>
public class DiskCollector : ICollector
{
    public string Name => "Disk";
    public bool IsEnabled { get; set; } = false;

    /// <summary>监控的磁盘分区</summary>
    public List<string> Drives { get; set; } = new() { "C:\\" };

    /// <summary>
    /// 采集硬盘数据
    /// </summary>
    public Task CollectAsync(SystemMetric metric)
    {
        try
        {
            // 获取第一个监控的磁盘信息
            var drive = Drives.FirstOrDefault() ?? "C:\\";
            var (usage, temperature) = GetDiskInfo(drive);

            metric.DiskUsage = usage;
            metric.DiskTemperature = temperature;
            metric.DiskLetter = drive;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"硬盘采集失败: {ex.Message}");
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// 获取硬盘信息
    /// </summary>
    private (float? usage, float? temperature) GetDiskInfo(string driveLetter)
    {
        float? usage = null;
        float? temperature = null;

        try
        {
            // 获取磁盘使用率
            var driveInfo = new DriveInfo(driveLetter);
            if (driveInfo.IsReady)
            {
                var totalSize = driveInfo.TotalSize;
                var freeSpace = driveInfo.TotalFreeSpace;
                var usedSpace = totalSize - freeSpace;
                usage = (float)(usedSpace * 100.0 / totalSize);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"获取磁盘使用率失败: {ex.Message}");
        }

        try
        {
            // 尝试获取硬盘温度（需要管理员权限和硬件支持）
            temperature = GetDiskTemperature();
        }
        catch
        {
            // 温度获取失败
        }

        return (usage, temperature);
    }

    /// <summary>
    /// 获取硬盘温度
    /// </summary>
    private float? GetDiskTemperature()
    {
        try
        {
            // 通过 WMI 获取存储设备温度
            using var searcher = new System.Management.ManagementObjectSearcher(
                "SELECT * FROM MSStorageDriver_ATAPISmartData");

            foreach (System.Management.ManagementObject obj in searcher.Get())
            {
                var vendorSpecific = (byte[])obj["VendorSpecific"];
                if (vendorSpecific != null && vendorSpecific.Length > 10)
                {
                    // 温度通常在 VendorSpecific 的特定偏移位置
                    // 不同厂商可能不同，这里取一个常见位置
                    var temp = vendorSpecific[5];
                    if (temp > 0 && temp < 100)
                    {
                        return temp;
                    }
                }
            }
        }
        catch
        {
            // SMART 数据不可用
        }

        try
        {
            // 备用方案：通过 WMI 存储温度
            using var searcher = new System.Management.ManagementObjectSearcher(
                "SELECT * FROM Win32_TemperatureProbe");

            foreach (System.Management.ManagementObject obj in searcher.Get())
            {
                var currentReading = obj["CurrentReading"];
                if (currentReading != null)
                {
                    return Convert.ToSingle(currentReading);
                }
            }
        }
        catch
        {
            // 温度探针不可用
        }

        return null;
    }

    /// <summary>
    /// 获取所有磁盘使用情况
    /// </summary>
    public List<DiskInfo> GetAllDiskInfo()
    {
        var result = new List<DiskInfo>();

        foreach (var driveLetter in Drives)
        {
            try
            {
                var driveInfo = new DriveInfo(driveLetter);
                if (driveInfo.IsReady)
                {
                    result.Add(new DiskInfo
                    {
                        DriveLetter = driveLetter,
                        TotalSizeGB = driveInfo.TotalSize / 1024f / 1024f / 1024f,
                        FreeSpaceGB = driveInfo.TotalFreeSpace / 1024f / 1024f / 1024f,
                        UsedSpaceGB = (driveInfo.TotalSize - driveInfo.TotalFreeSpace) / 1024f / 1024f / 1024f,
                        UsagePercentage = (float)((driveInfo.TotalSize - driveInfo.TotalFreeSpace) * 100.0 / driveInfo.TotalSize)
                    });
                }
            }
            catch
            {
                // 跳过不可用的磁盘
            }
        }

        return result;
    }
}

/// <summary>
/// 磁盘信息
/// </summary>
public class DiskInfo
{
    /// <summary>盘符</summary>
    public string DriveLetter { get; set; } = string.Empty;

    /// <summary>总容量 (GB)</summary>
    public float TotalSizeGB { get; set; }

    /// <summary>可用空间 (GB)</summary>
    public float FreeSpaceGB { get; set; }

    /// <summary>已用空间 (GB)</summary>
    public float UsedSpaceGB { get; set; }

    /// <summary>使用率 (%)</summary>
    public float UsagePercentage { get; set; }
}
