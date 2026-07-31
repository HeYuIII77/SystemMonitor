using Microsoft.EntityFrameworkCore;

namespace SystemMonitor.Server.Storage;

/// <summary>
/// 总端数据库上下文
/// </summary>
public class ServerDbContext : DbContext
{
    public DbSet<Machine> Machines { get; set; }
    public DbSet<MachineMetric> MachineMetrics { get; set; }
    public DbSet<MachineException> MachineExceptions { get; set; }
    public DbSet<NetworkCheckResult> NetworkCheckResults { get; set; }
    public DbSet<DatabaseCheckResult> DatabaseCheckResults { get; set; }
    public DbSet<MachineConfig> MachineConfigs { get; set; }

    private readonly string _dbPath;

    public ServerDbContext()
    {
        var appDir = AppDomain.CurrentDomain.BaseDirectory;
        _dbPath = Path.Combine(appDir, "server.db");
    }

    public ServerDbContext(IConfiguration configuration)
    {
        var appDir = AppDomain.CurrentDomain.BaseDirectory;
        _dbPath = Path.Combine(appDir, "server.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={_dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 配置 Machine
        modelBuilder.Entity<Machine>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MachineKey).IsRequired().HasMaxLength(200);
            entity.Property(e => e.MachineName).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.MachineKey).IsUnique();
            entity.HasIndex(e => e.LastReportTime);
        });

        // 配置 MachineMetric
        modelBuilder.Entity<MachineMetric>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MachineKey).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => new { e.MachineKey, e.CreateTime });
        });

        // 配置 MachineException
        modelBuilder.Entity<MachineException>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MachineKey).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => new { e.MachineKey, e.Time });
        });

        // 配置 NetworkCheckResult
        modelBuilder.Entity<NetworkCheckResult>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MachineKey).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => new { e.MachineKey, e.CreateTime });
        });

        // 配置 DatabaseCheckResult
        modelBuilder.Entity<DatabaseCheckResult>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MachineKey).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => new { e.MachineKey, e.CreateTime });
        });

        // 配置 MachineConfig
        modelBuilder.Entity<MachineConfig>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MachineKey).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.MachineKey).IsUnique();
        });
    }

    /// <summary>
    /// 初始化数据库
    /// </summary>
    public void Initialize()
    {
        Database.EnsureCreated();

        // 启用 WAL 模式
        using var connection = Database.GetDbConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA journal_mode=WAL;";
        command.ExecuteNonQuery();
    }
}

// ========== 实体类 ==========

/// <summary>
/// 机器注册信息
/// </summary>
public class Machine
{
    public long Id { get; set; }
    public string MachineKey { get; set; } = string.Empty;
    public string MachineName { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public DateTime LastReportTime { get; set; }
    public int Status { get; set; } // 0=离线, 1=在线
    public DateTime RegisterTime { get; set; } = DateTime.Now;
}

/// <summary>
/// 机器采集数据
/// </summary>
public class MachineMetric
{
    public long Id { get; set; }
    public string MachineKey { get; set; } = string.Empty;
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

/// <summary>
/// 机器异常记录
/// </summary>
public class MachineException
{
    public long Id { get; set; }
    public string MachineKey { get; set; } = string.Empty;
    public DateTime Time { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

/// <summary>
/// 网络检测结果
/// </summary>
public class NetworkCheckResult
{
    public long Id { get; set; }
    public string MachineKey { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Ip { get; set; } = string.Empty;
    public int Port { get; set; }
    public int Status { get; set; }
    public int Delay { get; set; }
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 数据库检测结果
/// </summary>
public class DatabaseCheckResult
{
    public long Id { get; set; }
    public string MachineKey { get; set; } = string.Empty;
    public string DatabaseType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Server { get; set; } = string.Empty;
    public int Status { get; set; }
    public int Delay { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 机器监控配置（单机上报到总端）
/// </summary>
public class MachineConfig
{
    public long Id { get; set; }
    public string MachineKey { get; set; } = string.Empty;
    public string ConfigJson { get; set; } = string.Empty;
    public DateTime UpdateTime { get; set; } = DateTime.Now;
}
