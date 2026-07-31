using System.Diagnostics;
using SystemMonitor.Core.Interfaces;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Core.Collectors;

/// <summary>
/// CPU 采集器（系统总使用率）
/// </summary>
public class CpuCollector : ICollector, IDisposable
{
    public string Name => "CPU";
    public bool IsEnabled { get; set; } = true;

    // 系统总 CPU 使用率计数器
    private readonly PerformanceCounter? _cpuCounter;
    private bool _firstRead = true;

    public CpuCollector()
    {
        try
        {
            _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            // 第一次调用 NextValue() 会初始化计数器，返回值不可靠，需要丢弃
            _cpuCounter.NextValue();
        }
        catch
        {
            // 性能计数器不可用时降级
            _cpuCounter = null;
        }
    }

    /// <summary>
    /// 采集 CPU 数据（系统总使用率）
    /// </summary>
    public Task CollectAsync(SystemMetric metric)
    {
        try
        {
            if (_cpuCounter != null)
            {
                // 第二次调用开始返回有效值
                if (_firstRead)
                {
                    _firstRead = false;
                    Thread.Sleep(200); // 短暂等待让计数器稳定
                }

                var cpuUsage = _cpuCounter.NextValue();
                cpuUsage = Math.Max(0, Math.Min(100, cpuUsage));
                metric.CpuUsage = (float)cpuUsage;
            }
            else
            {
                // 降级方案：用 WMI 获取 CPU 使用率
                metric.CpuUsage = GetCpuUsageViaWmi();
            }

            // 获取 CPU 温度（可能不支持）
            metric.CpuTemperature = GetCpuTemperature();

            // 获取最高占用进程
            var topProcess = GetTopCpuProcess();
            if (topProcess != null)
            {
                metric.TopCpuProcessName = topProcess.Name;
                metric.TopCpuProcessUsage = topProcess.CpuUsage;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"CPU 采集失败: {ex.Message}");
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// WMI 降级方案获取 CPU 使用率
    /// </summary>
    private float? GetCpuUsageViaWmi()
    {
        try
        {
            using var searcher = new System.Management.ManagementObjectSearcher(
                "SELECT LoadPercentage FROM Win32_Processor");

            foreach (System.Management.ManagementObject obj in searcher.Get())
            {
                return Convert.ToSingle(obj["LoadPercentage"]);
            }
        }
        catch
        {
            // WMI 查询失败
        }

        return null;
    }

    /// <summary>
    /// 获取 CPU 温度
    /// </summary>
    private float? GetCpuTemperature()
    {
        try
        {
            using var searcher = new System.Management.ManagementObjectSearcher(
                "SELECT * FROM MSAcpi_ThermalZoneTemperature");

            foreach (System.Management.ManagementObject obj in searcher.Get())
            {
                var temp = Convert.ToSingle(obj["CurrentTemperature"]);
                return (temp - 2732) / 10.0f;
            }
        }
        catch
        {
            // 温度获取失败
        }

        return null;
    }

    /// <summary>
    /// 获取 CPU 占用最高的进程
    /// </summary>
    private ProcessInfo? GetTopCpuProcess()
    {
        try
        {
            var processes = Process.GetProcesses();
            ProcessInfo? topProcess = null;
            float maxMemory = 0;

            // 简化：按内存排序找最占资源的进程
            foreach (var proc in processes)
            {
                try
                {
                    var memoryMB = proc.WorkingSet64 / 1024f / 1024f;
                    if (memoryMB > maxMemory)
                    {
                        maxMemory = memoryMB;
                        topProcess = new ProcessInfo
                        {
                            Pid = proc.Id,
                            Name = proc.ProcessName,
                            MemoryMB = memoryMB,
                            ThreadCount = proc.Threads.Count,
                            StartTime = proc.StartTime
                        };
                    }
                }
                catch
                {
                    // 跳过无权限访问的进程
                }
            }

            return topProcess;
        }
        catch
        {
            return null;
        }
    }

    public void Dispose()
    {
        _cpuCounter?.Dispose();
    }
}
