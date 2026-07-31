using System.Diagnostics;
using System.Text.Json;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Core.Helpers;

/// <summary>
/// 进程快照工具
/// </summary>
public static class SnapshotHelper
{
    private static readonly string SnapshotDir = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "Snapshots");

    /// <summary>
    /// 生成异常快照文件
    /// </summary>
    public static string? CreateSnapshot(string exceptionType, string description)
    {
        try
        {
            // 确保目录存在
            Directory.CreateDirectory(SnapshotDir);

            var snapshot = new ProcessSnapshot
            {
                Time = DateTime.Now,
                ExceptionType = exceptionType,
                Processes = GetProcessList()
            };

            var fileName = $"{DateTime.Now:yyyyMMdd_HHmmss}_{exceptionType}.json";
            var filePath = Path.Combine(SnapshotDir, fileName);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            var json = JsonSerializer.Serialize(snapshot, options);
            File.WriteAllText(filePath, json);

            return filePath;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"创建快照失败: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// 获取进程列表（按 CPU 排序）
    /// </summary>
    private static List<ProcessInfo> GetProcessList()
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
            .OrderByDescending(p => p.MemoryMB) // 按内存排序
            .Take(50) // 只保留前 50 个
            .ToList();
    }

    /// <summary>
    /// 清理过期快照文件
    /// </summary>
    public static void CleanupOldSnapshots(int retentionDays = 15)
    {
        try
        {
            if (!Directory.Exists(SnapshotDir)) return;

            var cutoff = DateTime.Now.AddDays(-retentionDays);
            var files = Directory.GetFiles(SnapshotDir, "*.json");

            foreach (var file in files)
            {
                var fileInfo = new FileInfo(file);
                if (fileInfo.LastWriteTime < cutoff)
                {
                    fileInfo.Delete();
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"清理快照失败: {ex.Message}");
        }
    }
}
