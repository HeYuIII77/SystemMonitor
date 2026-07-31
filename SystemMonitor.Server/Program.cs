using Microsoft.EntityFrameworkCore;
using SystemMonitor.Server.Services;
using SystemMonitor.Server.Storage;
using SystemMonitor.Storage;

var builder = WebApplication.CreateBuilder(args);

// 配置 Kestrel 监听地址
builder.WebHost.UseUrls("http://0.0.0.0:5000");

// 添加服务
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 注册总端数据库上下文
builder.Services.AddDbContext<ServerDbContext>();

// 注册写入队列服务（单例）
builder.Services.AddSingleton<WriteQueueService>();

// 注册数据接收服务
builder.Services.AddScoped<DataReceiveService>();

// 注册后台清理服务
builder.Services.AddHostedService<CleanupBackgroundService>();

// 配置 CORS（允许 Dashboard 访问）
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// 初始化数据库
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ServerDbContext>();
    dbContext.Initialize();
}

// 配置中间件
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.MapControllers();

// 启动写入队列服务
var writeQueue = app.Services.GetRequiredService<WriteQueueService>();
writeQueue.Start();

app.Run();
