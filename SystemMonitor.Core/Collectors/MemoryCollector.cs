using System.Diagnostics;
using SystemMonitor.Core.Interfaces;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Core.Collectors;

/// <summary>
/// 内存采集器
/// </summary>
public class MemoryCollector : ICollector
{
    public string Name => "Memory";
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// 采集内存数据
    /// </summary>
    public Task CollectAsync(SystemMetric metric)
    {
        try
        {
            // 获取系统内存信息
            var (totalGB, usedGB) = GetSystemMemory();
            metric.MemoryTotalGB = totalGB;
            metric.MemoryUsedGB = usedGB;
            metric.MemoryUsage = totalGB > 0 ? (usedGB / totalGB * 100) : 0;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"内存采集失败: {ex.Message}");
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// 获取系统内存信息（通过 GlobalMemoryStatusEx）
    /// </summary>
    private (float totalGB, float usedGB) GetSystemMemory()
    {
        var memInfo = new MEMORYSTATUSEX();
        if (GlobalMemoryStatusEx(memInfo))
        {
            float totalGB = memInfo.ullTotalPhys / 1024f / 1024f / 1024f;
            float availableGB = memInfo.ullAvailPhys / 1024f / 1024f / 1024f;
            float usedGB = totalGB - availableGB;
            return (totalGB, usedGB);
        }

        return (0, 0);
    }

    /// <summary>
    /// 获取内存占用最高的进程列表
    /// </summary>
    public List<ProcessInfo> GetTopMemoryProcesses(int count = 10)
    {
        var processes = Process.GetProcesses();
        var processList = new List<ProcessInfo>();

        foreach (var proc in processes)
        {
            try
            {
                processList.Add(new ProcessInfo
                {
                    Pid = proc.Id,
                    Name = proc.ProcessName,
                    MemoryMB = proc.WorkingSet64 / 1024f / 1024f,
                    ThreadCount = proc.Threads.Count,
                    StartTime = proc.StartTime
                });
            }
            catch
            {
                // 跳过无权限访问的进程
            }
        }

        return processList
            .OrderByDescending(p => p.MemoryMB)
            .Take(count)
            .ToList();
    }

    #region Windows API

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    private class MEMORYSTATUSEX
    {
        public uint dwLength = (uint)System.Runtime.InteropServices.Marshal.SizeOf(typeof(MEMORYSTATUSEX));
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }

    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    private static extern bool GlobalMemoryStatusEx(MEMORYSTATUSEX lpBuffer);

    #endregion
}
