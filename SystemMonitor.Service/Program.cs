using Microsoft.EntityFrameworkCore;
using SystemMonitor.Service;
using SystemMonitor.Storage;
using SystemMonitor.Storage.Repositories;

var builder = Host.CreateApplicationBuilder(args);

// 配置为 Windows Service
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "SystemMonitor Service";
});

// 注册数据库上下文
builder.Services.AddDbContext<MonitorDbContext>();

// 注册数据仓库
builder.Services.AddScoped<IMetricRepository, MetricRepository>();

// 注册清理服务
builder.Services.AddScoped<CleanupService>();

// 注册主监控服务
builder.Services.AddHostedService<Worker>();

// 配置日志
builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.AddEventLog(settings =>
    {
        settings.SourceName = "SystemMonitor";
        settings.LogName = "Application";
    });
});

var host = builder.Build();
host.Run();
