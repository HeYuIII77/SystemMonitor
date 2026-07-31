# Current Development Context

**Last updated**: 2026-07-31

## Currently Working On
- 发布部署优化 + 配置端体验完善

## Current Module
- SystemMonitor.Manager (托盘、服务管理、检测记录)
- SystemMonitor.Dashboard (卡片式状态展示)

## Completed This Session
- 修复 Manager 服务安装路径问题（GetServiceExePath 多路径搜索）
- 修复 sc.exe 超时时读取 ExitCode 抛异常
- Dashboard 网络/数据库检测改为卡片式当前状态 + 断连记录表格
- 检测结果按目标名称分组，只取最新状态，不累加历史
- Manager 新增"检测记录"页签（网络/数据库/异常记录，支持筛选）
- Manager 关闭窗口时弹窗确认（最小化到托盘 or 退出）
- Manager 服务控制页新增"服务独立运行"提示
- 改进安装/启动服务的错误提示（UAC 拒绝等）
- 所有项目自包含发布（内置 .NET 8 运行时，无需安装环境）
- 编写使用说明.md（部署文档）

## Not Yet Complete
- GPU 温度采集（nvidia-smi 不返回温度时需降级）
- 硬盘温度采集（需要 SMART 支持）

## Blockers
- （无）

## Next Steps
1. 测试完整流程：采集 → 推送 → Dashboard 实时显示
2. 验证离线补传功能
3. 测试异常快照功能
4. GPU/硬盘温度采集优化
