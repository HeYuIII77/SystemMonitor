using System.Text.Json;

namespace SystemMonitor.Dashboard.Services;

/// <summary>
/// Dashboard 数据服务
/// </summary>
public class DashboardDataService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<DashboardDataService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public DashboardDataService(
        IHttpClientFactory httpClientFactory,
        ILogger<DashboardDataService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    /// <summary>
    /// 获取所有机器列表
    /// </summary>
    public async Task<List<MachineInfo>> GetMachinesAsync()
    {
        try
        {
            var client = _httpClientFactory.CreateClient("ServerApi");
            var response = await client.GetAsync("/api/machines");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<MachineInfo>>(json, JsonOptions) ?? new List<MachineInfo>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取机器列表失败");
            return new List<MachineInfo>();
        }
    }

    /// <summary>
    /// 获取机器详情
    /// </summary>
    public async Task<MachineDetailDto?> GetMachineDetailAsync(string machineKey)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("ServerApi");
            var response = await client.GetAsync($"/api/machines/{machineKey}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<MachineDetailDto>(json, JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取机器详情失败: {Key}", machineKey);
            return null;
        }
    }

    /// <summary>
    /// 获取趋势数据
    /// </summary>
    public async Task<List<TrendData>> GetTrendDataAsync(string machineKey, int hours = 1)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("ServerApi");
            var response = await client.GetAsync($"/api/machines/{machineKey}/trends?hours={hours}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<TrendData>>(json, JsonOptions) ?? new List<TrendData>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取趋势数据失败: {Key}", machineKey);
            return new List<TrendData>();
        }
    }

    /// <summary>
    /// 获取异常记录
    /// </summary>
    public async Task<List<ExceptionInfo>> GetExceptionsAsync(string machineKey, int count = 50)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("ServerApi");
            var response = await client.GetAsync($"/api/machines/{machineKey}/exceptions?count={count}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ExceptionInfo>>(json, JsonOptions) ?? new List<ExceptionInfo>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取异常记录失败: {Key}", machineKey);
            return new List<ExceptionInfo>();
        }
    }

    /// <summary>
    /// 获取机器监控配置
    /// </summary>
    public async Task<MonitorConfigInfo?> GetMachineConfigAsync(string machineKey)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("ServerApi");
            var response = await client.GetAsync($"/api/machines/{machineKey}/config");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ConfigResponse>(json, JsonOptions);

            if (result == null || string.IsNullOrEmpty(result.ConfigJson) || result.ConfigJson == "{}")
                return null;

            return JsonSerializer.Deserialize<MonitorConfigInfo>(result.ConfigJson, JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取机器配置失败: {Key}", machineKey);
            return null;
        }
    }

    /// <summary>
    /// 获取网络检测结果（分页，仅失败）
    /// </summary>
    public async Task<(List<NetworkCheckResultInfo> Items, int Total)> GetNetworkCheckResultsAsync(string machineKey, int count = 20, int skip = 0, int? status = null)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("ServerApi");
            var url = $"/api/machines/{machineKey}/network-results?count={count}&skip={skip}";
            if (status.HasValue) url += $"&status={status.Value}";
            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<PagedResult<NetworkCheckResultInfo>>(json, JsonOptions);
            return (result?.Items ?? new(), result?.Total ?? 0);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取网络检测结果失败: {Key}", machineKey);
            return (new(), 0);
        }
    }

    /// <summary>
    /// 获取数据库检测结果（分页，可按状态过滤）
    /// </summary>
    public async Task<(List<DatabaseCheckResultInfo> Items, int Total)> GetDatabaseCheckResultsAsync(string machineKey, int count = 20, int skip = 0, int? status = null)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("ServerApi");
            var url = $"/api/machines/{machineKey}/database-results?count={count}&skip={skip}";
            if (status.HasValue) url += $"&status={status.Value}";
            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<PagedResult<DatabaseCheckResultInfo>>(json, JsonOptions);
            return (result?.Items ?? new(), result?.Total ?? 0);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取数据库检测结果失败: {Key}", machineKey);
            return (new(), 0);
        }
    }
}

// ========== 数据模型 ==========

public class MachineInfo
{
    public string MachineKey { get; set; } = string.Empty;
    public string MachineName { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public DateTime LastReportTime { get; set; }
    public int Status { get; set; }
    public DateTime RegisterTime { get; set; }
}

public class MachineDetailDto
{
    public MachineInfo? Machine { get; set; }
    public MetricData? LatestMetric { get; set; }
}

public class MetricData
{
    public DateTime CreateTime { get; set; }
    public float? CpuUsage { get; set; }
    public float? CpuTemperature { get; set; }
    public float? MemoryUsage { get; set; }
    public float? MemoryUsedGB { get; set; }
    public float? MemoryTotalGB { get; set; }
    public float? GpuUsage { get; set; }
    public float? GpuTemperature { get; set; }
    public float? DiskUsage { get; set; }
}

public class TrendData
{
    public DateTime CreateTime { get; set; }
    public float? CpuUsage { get; set; }
    public float? CpuTemperature { get; set; }
    public float? MemoryUsage { get; set; }
    public float? GpuUsage { get; set; }
    public float? DiskUsage { get; set; }
}

public class ExceptionInfo
{
    public long Id { get; set; }
    public DateTime Time { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

// ========== 配置相关模型 ==========

public class ConfigResponse
{
    public string ConfigJson { get; set; } = string.Empty;
    public DateTime? UpdateTime { get; set; }
}

public class MonitorConfigInfo
{
    public string? MachineName { get; set; }
    public int CollectInterval { get; set; }
    public bool CpuEnabled { get; set; }
    public float CpuThreshold { get; set; }
    public bool MemoryEnabled { get; set; }
    public float MemoryThreshold { get; set; }
    public bool GpuEnabled { get; set; }
    public bool DiskEnabled { get; set; }
    public bool NetworkCheckEnabled { get; set; }
    public List<NetworkTargetInfo>? NetworkTargets { get; set; }
    public bool DatabaseCheckEnabled { get; set; }
    public List<DatabaseTargetInfo>? DatabaseTargets { get; set; }
}

public class NetworkTargetInfo
{
    public string Name { get; set; } = string.Empty;
    public string Ip { get; set; } = string.Empty;
    public int Port { get; set; }
    public int Interval { get; set; }
}

public class DatabaseTargetInfo
{
    public string Name { get; set; } = string.Empty;
    public string DatabaseType { get; set; } = string.Empty;
    public string Server { get; set; } = string.Empty;
    public int Port { get; set; }
    public string? CheckMode { get; set; }
    public int Interval { get; set; }
}

// ========== 分页结果模型 ==========

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Total { get; set; }
}

// ========== 检测结果模型 ==========

public class NetworkCheckResultInfo
{
    public string Name { get; set; } = string.Empty;
    public string Ip { get; set; } = string.Empty;
    public int Port { get; set; }
    public int Status { get; set; }
    public int Delay { get; set; }
    public DateTime CreateTime { get; set; }
}

public class DatabaseCheckResultInfo
{
    public string DatabaseType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Server { get; set; } = string.Empty;
    public int Status { get; set; }
    public int Delay { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreateTime { get; set; }
}
