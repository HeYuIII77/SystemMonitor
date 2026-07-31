using System.Diagnostics;
using System.Net.Sockets;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Core.Collectors;

/// <summary>
/// 网络连通性检测器
/// </summary>
public class NetworkCollector
{
    /// <summary>
    /// 检测 TCP 端口连通性
    /// </summary>
    public async Task<NetworkCheckLog> CheckAsync(NetworkTarget target)
    {
        var log = new NetworkCheckLog
        {
            Name = target.Name,
            Ip = target.Ip,
            Port = target.Port,
            CreateTime = DateTime.Now
        };

        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var client = new TcpClient();
            var connectTask = client.ConnectAsync(target.Ip, target.Port);
            var timeoutTask = Task.Delay(5000); // 5秒超时

            var completedTask = await Task.WhenAny(connectTask, timeoutTask);

            if (completedTask == timeoutTask)
            {
                log.Status = 0;
                log.Delay = 5000;
                log.ErrorMessage = "连接超时 (5000ms)";
            }
            else
            {
                await connectTask; // 确保异常被抛出
                stopwatch.Stop();
                log.Status = 1;
                log.Delay = (int)stopwatch.ElapsedMilliseconds;
            }
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            log.Status = 0;
            log.Delay = (int)stopwatch.ElapsedMilliseconds;
            log.ErrorMessage = ex.Message;
        }

        return log;
    }
}
