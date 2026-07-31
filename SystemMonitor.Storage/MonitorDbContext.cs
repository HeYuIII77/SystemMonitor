using Microsoft.EntityFrameworkCore;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Storage;

/// <summary>
/// 监控数据库上下文
/// </summary>
public class MonitorDbContext : DbContext
{
    public DbSet<SystemMetric> SystemMetrics { get; set; }
    public DbSet<ExceptionLog> ExceptionLogs { get; set; }
    public DbSet<NetworkCheckLog> NetworkCheckLogs { get; set; }
    public DbSet<DatabaseCheckLog> DatabaseCheckLogs { get; set; }
    public DbSet<AppSetting> AppSettings { get; set; }

    private readonly string _dbPath;

    public MonitorDbContext()
    {
        // 使用 ProgramData 目录作为共享路径
        var programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
        var appDir = Path.Combine(programData, "SystemMonitor");
        Directory.CreateDirectory(appDir);
        _dbPath = Path.Combine(appDir, "monitor.db");
    }

    public MonitorDbContext(string dbPath)
    {
        _dbPath = dbPath;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={_dbPath}");

        // 启用 WAL 模式提高并发性能
        optionsBuilder.UseSqlite(sqliteOptions =>
        {
            sqliteOptions.CommandTimeout(30);
        });
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 配置 SystemMetric
        modelBuilder.Entity<SystemMetric>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreateTime).IsRequired();
            entity.HasIndex(e => e.CreateTime);
        });

        // 配置 ExceptionLog
        modelBuilder.Entity<ExceptionLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Time).IsRequired();
            entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Level).IsRequired().HasMaxLength(20);
            entity.HasIndex(e => e.Time);
            entity.HasIndex(e => e.Type);
        });

        // 配置 NetworkCheckLog
        modelBuilder.Entity<NetworkCheckLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Ip).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.CreateTime);
        });

        // 配置 DatabaseCheckLog
        modelBuilder.Entity<DatabaseCheckLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DatabaseType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Server).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.CreateTime);
        });

        // 配置 AppSetting
        modelBuilder.Entity<AppSetting>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Value).IsRequired();
            entity.HasIndex(e => e.Key).IsUnique();
        });
    }

    /// <summary>
    /// 初始化数据库（自动创建表结构）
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
