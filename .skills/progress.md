# Development Progress

## 2026-07-31

### Completed
- 搭建完整解决方案结构
- 实现第一阶段：基础框架 + CPU/内存监控 + 总端 + Dashboard
- 实现第二阶段：网络检测 + 数据库检测 + GPU/硬盘采集器
- 实现第三阶段：WinForms 配置管理端 + 服务控制 + 配置导出/导入
- 实现第四阶段：异常快照 + 离线补传 + 快照查看页面
- 实现第五阶段：部署脚本 + 使用说明

### Added
- SystemMonitor.Core 项目 (采集器、数据模型、接口、工具类)
- SystemMonitor.Storage 项目 (SQLite存储、数据仓库、清理服务)
- SystemMonitor.Service 项目 (Windows Service后台监控)
- SystemMonitor.Server 项目 (总端 API 服务)
- SystemMonitor.Dashboard 项目 (Blazor Web Dashboard)
- SystemMonitor.Manager 项目 (WinForms 配置管理端)
- install-service.bat (服务安装脚本)
- uninstall-service.bat (服务卸载脚本)
- start-server.bat (总端启动脚本)
- 使用说明.md (用户手册)
- 开发规划与系统需求说明.md (设计文档)

### Modified
- 修复 NuGet 包版本兼容性问题
- 修复 TargetFramework 统一为 net8.0-windows
- 修复 Blazor 页面类型名冲突 (MachineDetail → MachineDetailDto)
- 修复 dynamic 类型导致数据丢失
- 修复机器在线状态判断逻辑
- 修复数据库路径不一致问题
- 修复 bat 文件中文编码问题

---

### 功能完善与 Bug 修复 (下午)

#### Completed
- 修复 CPU 使用率计算（进程级 → 系统总 CPU，PerformanceCounter + WMI 降级）
- 网页全部改成简体中文
- Dashboard 每秒自动刷新（无闪烁）
- Manager 集成服务安装/卸载功能
- 总端展示单机监控配置（采集项、网络检测目标、数据库检测目标）
- Dashboard 展示网络检测和数据库检测结果
- GPU 采集改用 nvidia-smi（WMI 降级）
- 修复 Worker 未推送检测结果的 Bug

#### Added
- Server: MachineConfig 实体 + 配置接收/查询 API
- Server: 网络检测结果和数据库检测结果查询 API
- Dashboard: 监控配置展示区域
- Dashboard: 网络检测结果和数据库检测结果表格
- Dashboard: NetworkCheckResultInfo / DatabaseCheckResultInfo 数据模型
- Service: PushConfigToServerAsync / PushDatabaseToServerAsync / PushNetworkToServerAsync
- Service: MySqlConnector NuGet 包依赖
- Manager: 安装服务 / 卸载服务按钮

#### Modified
- CpuCollector: 改用 PerformanceCounter("Processor", "% Processor Time", "_Total")
- GpuCollector: 改用 nvidia-smi 优先，WMI 降级
- Worker: 数据库检测循环补充推送逻辑
- Worker: 网络检测循环补充推送逻辑
- Home.razor: 去掉自动刷新闪烁，实现 IDisposable
- MachineDetail.razor: 去掉闪烁 + 加载检测结果 + 监控配置展示
- NavMenu.razor: 删除 Counter/Weather，改为中文
- App.razor: lang="en" → lang="zh-CN"
- start-server.bat: dotnet run → dotnet xxx.dll，cmd /c → cmd /k

---

### Manager 服务安装修复 + Dashboard 状态显示优化

#### Completed
- 修复 Manager 服务安装路径找不到 EXE 的问题（多路径搜索）
- 修复 sc.exe 超时时读取 ExitCode 抛异常的问题
- Dashboard 网络/数据库检测状态改为圆形色块 + 文字（绿色=连通，红色=不连通）

#### Modified
- Form1.cs: GetServiceExePath() 改为按优先级搜索 5 个候选路径
- Form1.cs: btnInstall_Click 增加 WaitForExit 返回值检查，避免超时异常
- MachineDetail.razor: 状态列从 pill badge 改为 .status-dot 圆形色块
- MachineDetail.razor: 状态文字从"正常/异常"改为"连通/不连通"
- MachineDetail.razor: 网络/数据库检测改为卡片式当前状态 + 断连记录表格（不累加历史，只按目标显示最新状态 + 失败记录）
- Manager: 新增"检测记录"页签，可查看本地所有网络/数据库检测记录，支持筛选全部/仅失败
- Manager: 检测记录新增"异常记录"类型，可查看 CPU/内存/GPU 等报警历史，支持筛选全部/仅Error
- Manager: 关闭窗口时弹窗确认（最小化到托盘 or 退出），服务运行中会提示"服务独立运行不受影响"
- Manager: 服务控制页新增"服务独立运行"提示标签（已安装时显示）
- Manager: 改进安装/启动服务的错误提示（UAC 拒绝、权限不足等）

---

### 自包含发布 + 部署文档

#### Completed
- 所有项目自包含发布（win-x64，内置 .NET 8 运行时）
- 编写 out/使用说明.md（部署文档，含目录结构、启动方式、配置流程、常见问题）

#### Added
- out/Server/ — 总端 API（119MB，自包含）
- out/Dashboard/ — Web 监控大屏（116MB，自包含）
- out/Manager/ — 配置端 + Service（267MB，自包含）
- out/使用说明.md — 完整部署文档

---

### 断连记录分页

#### Modified
- Server: MachinesController 网络/数据库检测结果 API 新增 skip 参数，返回 { items, total }
- Server: DataReceiveService 查询方法改为只查 Status==0 的失败记录，支持 Skip/Take 分页
- Dashboard: DashboardDataService 适配分页响应格式，新增 PagedResult<T> 模型
- Dashboard: MachineDetail.razor 断连记录支持翻页（每页 15 条，首页/上一页/下一页/末页）
- Dashboard: 自动刷新只更新状态卡片，不重复加载断连记录

---

### 分页修复 + 图标 + 弹窗优化

#### Modified
- Server: API 新增 status 可选过滤参数，状态卡片取全部记录，断连记录只取 Status==0
- Dashboard: 断连记录每页 15 条，支持首页/上一页/下一页/末页
- Manager: 关闭确认弹窗按钮从"是/否"改为"最小化/退出"（自定义 Form 替代 MessageBox）
- 所有项目 csproj 添加 ApplicationIcon=logo.ico
- Manager 托盘图标改为读取 logo.ico

#### Added
- README.md — 项目文档（架构、快速开始、技术栈、API、FAQ）
- LICENSE — MIT 许可证
