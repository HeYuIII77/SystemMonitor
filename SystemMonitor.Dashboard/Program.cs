using SystemMonitor.Dashboard.Components;
using SystemMonitor.Dashboard.Services;

var builder = WebApplication.CreateBuilder(args);

// 配置监听地址
builder.WebHost.UseUrls("http://0.0.0.0:5001");

// 添加服务
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 注册 HTTP 客户端（用于调用总端 API）
builder.Services.AddHttpClient("ServerApi", client =>
{
    client.BaseAddress = new Uri("http://localhost:5000");
    client.Timeout = TimeSpan.FromSeconds(10);
});

// 注册数据服务
builder.Services.AddScoped<DashboardDataService>();

var app = builder.Build();

// 配置中间件
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
