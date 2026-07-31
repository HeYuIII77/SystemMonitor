using System.Diagnostics;
using SystemMonitor.Core.Interfaces;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Core.Collectors;

/// <summary>
/// GPU 采集器
/// </summary>
public class GpuCollector : ICollector
{
    public string Name => "GPU";
    public bool IsEnabled { get; set; } = false;

    /// <summary>
    /// 采集 GPU 数据
    /// </summary>
    public Task CollectAsync(SystemMetric metric)
    {
        try
        {
            // 优先尝试 nvidia-smi（NVIDIA 显卡）
            if (TryGetNvidiaGpu(out var usage, out var temperature, out var memoryMB))
            {
                metric.GpuUsage = usage;
                metric.GpuTemperature = temperature;
            }
            else
            {
                // 降级到 WMI
                var (wmiUsage, wmiTemp, _) = GetGpuInfoViaWmi();
                metric.GpuUsage = wmiUsage;
                metric.GpuTemperature = wmiTemp;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"GPU 采集失败: {ex.Message}");
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// 通过 nvidia-smi 获取 NVIDIA GPU 信息
    /// </summary>
    private bool TryGetNvidiaGpu(out float? usage, out float? temperature, out float? memoryMB)
    {
        usage = null;
        temperature = null;
        memoryMB = null;

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "nvidia-smi",
                Arguments = "--query-gpu=utilization.gpu,temperature.gpu,memory.used,memory.total --format=csv,noheader,nounits",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            if (process == null) return false;

            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit(3000);

            if (string.IsNullOrWhiteSpace(output)) return false;

            // 解析第一行（多 GPU 时取第一个）
            var line = output.Split('\n', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            if (string.IsNullOrWhiteSpace(line)) return false;

            var parts = line.Split(',', StringSplitOptions.TrimEntries);
            if (parts.Length >= 2)
            {
                if (float.TryParse(parts[0], out var u)) usage = u;
                if (float.TryParse(parts[1], out var t)) temperature = t;
                if (parts.Length >= 4 &&
                    float.TryParse(parts[2], out var used) &&
                    float.TryParse(parts[3], out var total) &&
                    total > 0)
                {
                    memoryMB = used;
                }
                return true;
            }
        }
        catch
        {
            // nvidia-smi 不可用
        }

        return false;
    }

    /// <summary>
    /// 通过 WMI 获取 GPU 信息（降级方案）
    /// </summary>
    private (float? usage, float? temperature, float? memoryUsage) GetGpuInfoViaWmi()
    {
        float? usage = null;
        float? temperature = null;

        try
        {
            using var searcher = new System.Management.ManagementObjectSearcher(
                "SELECT * FROM Win32_PerfFormattedData_GPUPerformanceCounters_GPUEngine");

            foreach (System.Management.ManagementObject obj in searcher.Get())
            {
                var utilization = Convert.ToSingle(obj["UtilizationPercentage"]);
                if (utilization > (usage ?? 0))
                {
                    usage = utilization;
                }
            }
        }
        catch
        {
            // WMI GPU 计数器不可用
        }

        try
        {
            using var searcher = new System.Management.ManagementObjectSearcher(
                "SELECT * FROM MSAcpi_ThermalZoneTemperature");

            foreach (System.Management.ManagementObject obj in searcher.Get())
            {
                var temp = Convert.ToSingle(obj["CurrentTemperature"]);
                temperature = (temp - 2732) / 10.0f;
                break;
            }
        }
        catch
        {
            // 温度不可用
        }

        return (usage, temperature, null);
    }
}
