using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using SystemMonitor.Server.Storage;

namespace SystemMonitor.Server.Services;

/// <summary>
/// 写入队列服务（串行写入 SQLite，避免并发冲突）
/// </summary>
public class WriteQueueService : IDisposable
{
    private readonly ILogger<WriteQueueService> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    // 内存队列
    private readonly ConcurrentQueue<Func<ServerDbContext, Task>> _queue = new();

    // 队列满时的最大容量
    private const int MaxQueueSize = 10000;

    // 批量写入大小
    private const int BatchSize = 100;

    // 刷新间隔
    private readonly TimeSpan _flushInterval = TimeSpan.FromSeconds(5);

    private CancellationTokenSource? _cts;
    private Task? _processTask;

    public WriteQueueService(ILogger<WriteQueueService> logger, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    /// <summary>
    /// 启动后台处理任务
    /// </summary>
    public void Start()
    {
        _cts = new CancellationTokenSource();
        _processTask = Task.Run(() => ProcessQueueAsync(_cts.Token));
        _logger.LogInformation("写入队列服务已启动");
    }

    /// <summary>
    /// 入队采集数据
    /// </summary>
    public void EnqueueMetric(string machineKey, MachineMetric metric)
    {
        if (_queue.Count >= MaxQueueSize)
        {
            // 队列满时丢弃最旧的
            _queue.TryDequeue(out _);
            _logger.LogWarning("写入队列已满，丢弃最旧数据");
        }

        _queue.Enqueue(async db =>
        {
            db.MachineMetrics.Add(metric);
            await db.SaveChangesAsync();
        });
    }

    /// <summary>
    /// 入队异常记录
    /// </summary>
    public void EnqueueException(string machineKey, MachineException exception)
    {
        if (_queue.Count >= MaxQueueSize)
        {
            _queue.TryDequeue(out _);
        }

        _queue.Enqueue(async db =>
        {
            db.MachineExceptions.Add(exception);
            await db.SaveChangesAsync();
        });
    }

    /// <summary>
    /// 入队网络检测结果
    /// </summary>
    public void EnqueueNetworkCheck(string machineKey, NetworkCheckResult result)
    {
        if (_queue.Count >= MaxQueueSize)
        {
            _queue.TryDequeue(out _);
        }

        _queue.Enqueue(async db =>
        {
            db.NetworkCheckResults.Add(result);
            await db.SaveChangesAsync();
        });
    }

    /// <summary>
    /// 入队数据库检测结果
    /// </summary>
    public void EnqueueDatabaseCheck(string machineKey, DatabaseCheckResult result)
    {
        if (_queue.Count >= MaxQueueSize)
        {
            _queue.TryDequeue(out _);
        }

        _queue.Enqueue(async db =>
        {
            db.DatabaseCheckResults.Add(result);
            await db.SaveChangesAsync();
        });
    }

    /// <summary>
    /// 后台处理队列
    /// </summary>
    private async Task ProcessQueueAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(_flushInterval, cancellationToken);

                if (_queue.IsEmpty)
                    continue;

                // 批量处理队列
                var processed = 0;
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ServerDbContext>();

                while (processed < BatchSize && _queue.TryDequeue(out var action))
                {
                    try
                    {
                        await action(db);
                        processed++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "处理队列项失败");
                    }
                }

                if (processed > 0)
                {
                    _logger.LogDebug("已处理 {Count} 条队列项", processed);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "队列处理异常");
            }
        }
    }

    /// <summary>
    /// 获取队列长度
    /// </summary>
    public int GetQueueLength() => _queue.Count;

    public void Dispose()
    {
        _cts?.Cancel();
        _processTask?.Wait(TimeSpan.FromSeconds(5));
        _cts?.Dispose();
    }
}
