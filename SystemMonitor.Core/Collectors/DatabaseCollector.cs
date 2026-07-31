using System.Data.Common;
using System.Diagnostics;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Core.Collectors;

/// <summary>
/// 数据库健康检测器
/// </summary>
public class DatabaseCollector
{
    /// <summary>
    /// 检测数据库连通性
    /// </summary>
    public async Task<DatabaseCheckLog> CheckAsync(DatabaseTarget target)
    {
        var log = new DatabaseCheckLog
        {
            DatabaseType = target.DatabaseType,
            Name = target.Name,
            Server = $"{target.Server}:{target.Port}",
            CreateTime = DateTime.Now
        };

        var stopwatch = Stopwatch.StartNew();

        try
        {
            if (target.CheckMode == "Port")
            {
                // 端口检测模式
                await CheckPortAsync(target.Server, target.Port);
            }
            else
            {
                // 数据库检测模式（执行 SELECT 1）
                await CheckDatabaseAsync(target);
            }

            stopwatch.Stop();
            log.Status = 1;
            log.Delay = (int)stopwatch.ElapsedMilliseconds;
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

    /// <summary>
    /// 端口检测
    /// </summary>
    private async Task CheckPortAsync(string server, int port)
    {
        using var client = new System.Net.Sockets.TcpClient();
        var connectTask = client.ConnectAsync(server, port);
        var timeoutTask = Task.Delay(5000);

        var completedTask = await Task.WhenAny(connectTask, timeoutTask);
        if (completedTask == timeoutTask)
            throw new TimeoutException("端口连接超时");

        await connectTask;
    }

    /// <summary>
    /// 数据库检测（执行 SELECT 1）
    /// </summary>
    private async Task CheckDatabaseAsync(DatabaseTarget target)
    {
        var connectionString = BuildConnectionString(target);

        using var connection = CreateConnection(target.DatabaseType, connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT 1";
        command.CommandTimeout = 5;
        await command.ExecuteScalarAsync();
    }

    /// <summary>
    /// 构建连接字符串
    /// </summary>
    private string BuildConnectionString(DatabaseTarget target)
    {
        return target.DatabaseType switch
        {
            "SQL Server" =>
                $"Server={target.Server},{target.Port};User Id={target.Username};Password={target.Password};Connection Timeout=5;",
            "MySQL" =>
                $"Server={target.Server};Port={target.Port};Uid={target.Username};Pwd={target.Password};Connection Timeout=5;",
            "Oracle" =>
                $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={target.Server})(PORT={target.Port}))(CONNECT_DATA=(SERVICE_NAME=ORCL)));User Id={target.Username};Password={target.Password};Connection Timeout=5;",
            _ => throw new NotSupportedException($"不支持的数据库类型: {target.DatabaseType}")
        };
    }

    /// <summary>
    /// 创建数据库连接
    /// </summary>
    private DbConnection CreateConnection(string databaseType, string connectionString)
    {
        return databaseType switch
        {
            "SQL Server" => new Microsoft.Data.SqlClient.SqlConnection(connectionString),
            "MySQL" => CreateMySqlConnection(connectionString),
            "Oracle" => CreateOracleConnection(connectionString),
            _ => throw new NotSupportedException($"不支持的数据库类型: {databaseType}")
        };
    }

    /// <summary>
    /// 创建 MySQL 连接（需要 MySqlConnector 包）
    /// </summary>
    private DbConnection CreateMySqlConnection(string connectionString)
    {
        // 使用反射创建，避免直接依赖
        var assembly = System.Reflection.Assembly.Load("MySqlConnector");
        var type = assembly.GetType("MySqlConnector.MySqlConnection");
        return (DbConnection)Activator.CreateInstance(type!, connectionString)!;
    }

    /// <summary>
    /// 创建 Oracle 连接（需要 Oracle.ManagedDataAccess 包）
    /// </summary>
    private DbConnection CreateOracleConnection(string connectionString)
    {
        var assembly = System.Reflection.Assembly.Load("Oracle.ManagedDataAccess");
        var type = assembly.GetType("Oracle.ManagedDataAccess.Client.OracleConnection");
        return (DbConnection)Activator.CreateInstance(type!, connectionString)!;
    }
}
