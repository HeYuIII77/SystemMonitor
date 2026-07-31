using Microsoft.AspNetCore.Mvc;
using SystemMonitor.Server.Services;

namespace SystemMonitor.Server.Controllers;

/// <summary>
/// 数据上报接口
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ReportController : ControllerBase
{
    private readonly DataReceiveService _receiveService;
    private readonly ILogger<ReportController> _logger;

    public ReportController(DataReceiveService receiveService, ILogger<ReportController> logger)
    {
        _receiveService = receiveService;
        _logger = logger;
    }

    /// <summary>
    /// 上报采集数据
    /// </summary>
    [HttpPost("metrics")]
    public async Task<IActionResult> ReportMetrics([FromBody] MetricReportRequest request)
    {
        try
        {
            await _receiveService.ReceiveMetricAsync(
                request.MachineKey,
                request.MachineName,
                request.Timestamp,
                request.Metrics);

            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "接收采集数据失败");
            return StatusCode(500, new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// 上报异常事件
    /// </summary>
    [HttpPost("exceptions")]
    public async Task<IActionResult> ReportException([FromBody] ExceptionReportRequest request)
    {
        try
        {
            await _receiveService.ReceiveExceptionAsync(
                request.MachineKey,
                request.Timestamp,
                request.Type,
                request.Level,
                request.Description);

            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "接收异常数据失败");
            return StatusCode(500, new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// 上报网络检测结果
    /// </summary>
    [HttpPost("network")]
    public async Task<IActionResult> ReportNetwork([FromBody] NetworkReportRequest request)
    {
        try
        {
            await _receiveService.ReceiveNetworkCheckAsync(request.MachineKey, request.Data);
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "接收网络检测数据失败");
            return StatusCode(500, new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// 上报数据库检测结果
    /// </summary>
    [HttpPost("database")]
    public async Task<IActionResult> ReportDatabase([FromBody] DatabaseReportRequest request)
    {
        try
        {
            await _receiveService.ReceiveDatabaseCheckAsync(request.MachineKey, request.Data);
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "接收数据库检测数据失败");
            return StatusCode(500, new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// 心跳
    /// </summary>
    [HttpPost("heartbeat")]
    public async Task<IActionResult> Heartbeat([FromBody] HeartbeatRequest request)
    {
        try
        {
            await _receiveService.ReceiveHeartbeatAsync(
                request.MachineKey,
                request.MachineName,
                request.Timestamp);

            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "处理心跳失败");
            return StatusCode(500, new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// 上报监控配置
    /// </summary>
    [HttpPost("config")]
    public async Task<IActionResult> ReportConfig([FromBody] ConfigReportRequest request)
    {
        try
        {
            await _receiveService.ReceiveConfigAsync(request.MachineKey, request.ConfigJson);
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "接收配置数据失败");
            return StatusCode(500, new { success = false, error = ex.Message });
        }
    }
}

// ========== 请求模型 ==========

public class MetricReportRequest
{
    public string MachineKey { get; set; } = string.Empty;
    public string MachineName { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public MetricsData? Metrics { get; set; }
}

public class MetricsData
{
    public float? CpuUsage { get; set; }
    public float? CpuTemperature { get; set; }
    public float? MemoryUsage { get; set; }
    public float? MemoryUsedGB { get; set; }
    public float? MemoryTotalGB { get; set; }
    public float? GpuUsage { get; set; }
    public float? GpuTemperature { get; set; }
    public float? DiskUsage { get; set; }
}

public class ExceptionReportRequest
{
    public string MachineKey { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class NetworkReportRequest
{
    public string MachineKey { get; set; } = string.Empty;
    public NetworkCheckData? Data { get; set; }
}

public class NetworkCheckData
{
    public string Name { get; set; } = string.Empty;
    public string Ip { get; set; } = string.Empty;
    public int Port { get; set; }
    public int Status { get; set; }
    public int Delay { get; set; }
}

public class DatabaseReportRequest
{
    public string MachineKey { get; set; } = string.Empty;
    public DatabaseCheckData? Data { get; set; }
}

public class DatabaseCheckData
{
    public string DatabaseType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Server { get; set; } = string.Empty;
    public int Status { get; set; }
    public int Delay { get; set; }
    public string? ErrorMessage { get; set; }
}

public class HeartbeatRequest
{
    public string MachineKey { get; set; } = string.Empty;
    public string MachineName { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

public class ConfigReportRequest
{
    public string MachineKey { get; set; } = string.Empty;
    public string ConfigJson { get; set; } = string.Empty;
}
