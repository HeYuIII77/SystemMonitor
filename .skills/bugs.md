# Bug Tracker

## Bug: CPU/内存使用率显示为 -%

**Status**: Resolved — 改用具体类型 MetricsData 代替 dynamic
**Reproduction**: 单机推送数据后，Dashboard 显示 CPU 和内存为 -%
**Impact**: 核心监控数据无法显示
**Resolution**: 将 API 请求模型中的 dynamic 改为具体类型 MetricsData，正确反序列化数据

---

## Bug: 服务未启动但 Dashboard 显示在线

**Status**: Resolved — 改为实时判断在线状态
**Reproduction**: 停止服务后，Dashboard 仍显示机器在线
**Impact**: 无法正确反映机器状态
**Resolution**: 查询机器列表时动态计算在线状态，超过 2 分钟未上报视为离线

---

## Bug: Manager 配置后 Service 读不到配置

**Status**: Resolved — 统一数据库路径到 ProgramData
**Reproduction**: 在 Manager 中配置总端地址，Service 启动后仍使用默认配置
**Impact**: 配置无法生效
**Resolution**: Manager 和 Service 共享 C:\ProgramData\SystemMonitor\monitor.db

---

## Bug: bat 文件中文乱码

**Status**: Resolved — 改为英文
**Reproduction**: 运行 start-server.bat 显示乱码
**Impact**: 脚本无法正常执行
**Resolution**: 所有 bat 文件改为英文提示

---

## Bug: dotnet run 找不到项目

**Status**: Resolved — 使用 dotnet xxx.dll 运行
**Reproduction**: 在发布目录运行 dotnet run 提示找不到项目
**Impact**: 无法启动服务
**Resolution**: 发布后使用 dotnet SystemMonitor.Server.dll 运行

---

## Bug: CPU 使用率显示 0.1%（应为 13%）

**Status**: Resolved — 改用 PerformanceCounter 采集系统总 CPU
**Reproduction**: Dashboard 显示 CPU 0.1%，任务管理器显示 13%
**Impact**: CPU 使用率数据不准确
**Resolution**: CpuCollector 从 Process.GetCurrentProcess() 改为 PerformanceCounter("Processor", "% Processor Time", "_Total")

---

## Bug: Dashboard 每秒刷新导致页面闪烁

**Status**: Resolved — 去掉自动刷新的 loading 状态
**Reproduction**: 开启自动刷新后页面每秒闪烁
**Impact**: 用户体验差
**Resolution**: LoadData 区分首次加载（showLoading=true）和静默刷新（showLoading=false）

---

## Bug: Blazor StateHasChanged 线程异常

**Status**: Resolved — 用 InvokeAsync 包装
**Reproduction**: Dashboard 启动后崩溃，报 InvalidOperationException
**Impact**: Dashboard 无法使用
**Resolution**: Timer 回调中用 InvokeAsync(async () => { await LoadData(); }) 包装

---

## Bug: 数据库/网络检测结果未推送到总端

**Status**: Resolved — Worker 补充推送逻辑
**Reproduction**: 配置了数据库检测目标，Dashboard 查看无结果
**Impact**: 检测结果无法在总端展示
**Resolution**: Worker 的 RunDatabaseCheckLoopAsync 和 RunNetworkCheckLoopAsync 中补充 PushDatabaseToServerAsync / PushNetworkToServerAsync 调用

---

## Bug: Service 缺少 MySqlConnector 导致 MySQL 检测失败

**Status**: Resolved — 添加 NuGet 包
**Reproduction**: 配置 MySQL 检测目标后检测一直失败
**Impact**: MySQL 数据库检测不可用
**Resolution**: 给 SystemMonitor.Service.csproj 添加 MySqlConnector 2.3.* 包引用

---

## Bug: GPU 使用率显示 -%

**Status**: Resolved — 改用 nvidia-smi
**Reproduction**: Dashboard 显示 GPU 为 -%
**Impact**: GPU 数据无法采集
**Resolution**: GpuCollector 改为优先使用 nvidia-smi 查询，WMI 作为降级方案

---

## Bug: 启动 bat 窗口闪退无法看报错

**Status**: Resolved — cmd /c 改为 cmd /k
**Reproduction**: 双击 start-server.bat 后窗口立即关闭
**Impact**: 无法排查启动错误
**Resolution**: start-server.bat 中 cmd /c 改为 cmd /k，窗口保留显示错误信息
