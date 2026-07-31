# Project Overview

## 项目名称
System Monitor - 单机系统健康监控平台

## 定位
面向开发人员、系统集成工程师、工业现场维护人员的轻量级监控系统，用于记录计算机运行状态、硬件性能异常、网络连通性以及数据库服务健康情况。

## 核心架构
**单机自治 + 服务总端汇聚**
- 每台单机独立监控自身状态，本地存储
- 单机实时向总端推送数据
- 总端不在线时单机继续运行，恢复后自动补传

## 技术栈

| 组件 | 技术 | 说明 |
|------|------|------|
| 核心逻辑 | .NET 8 Class Library | CPU/内存/GPU/硬盘/网络/数据库采集 |
| 单机服务 | .NET 8 Worker Service | Windows Service 后台运行 |
| 配置管理 | .NET 8 WinForms | 简单清晰，给实施人员用 |
| 总端 API | .NET 8 ASP.NET Core | 接收单机上报，提供查询接口 |
| Web Dashboard | .NET 8 Blazor Server | 仪表盘，给客户看 |
| 数据存储 | SQLite + WAL模式 | 零配置，写入队列串行落盘 |

## 目录结构

```
SystemMonitor/
├── SystemMonitor.Core/           # 核心监控逻辑
│   ├── Collectors/               # 采集器 (CPU/内存/GPU/硬盘/网络/数据库)
│   ├── Models/                   # 数据模型
│   ├── Interfaces/               # 接口定义
│   └── Helpers/                  # 工具类 (快照、加密)
│
├── SystemMonitor.Storage/        # 数据存储层
│   ├── MonitorDbContext.cs       # EF Core + SQLite (WAL模式)
│   ├── Repositories/             # 数据仓库
│   └── CleanupService.cs         # 数据清理
│
├── SystemMonitor.Service/        # 单机后台服务
│   ├── Worker.cs                 # 主采集循环 + 推送 + 异常检测
│   └── Program.cs                # Windows Service 注册
│
├── SystemMonitor.Server/         # 总端 API 服务 (端口 5000)
│   ├── Controllers/              # API 控制器
│   ├── Services/                 # 写入队列 + 数据接收
│   └── Storage/                  # 总端数据库
│
├── SystemMonitor.Dashboard/      # 总端 Web Dashboard (端口 5001)
│   └── Components/Pages/         # Blazor 页面
│
└── SystemMonitor.Manager/        # 配置管理端 (WinForms)
```

## 目标用户

| 角色 | 使用场景 |
|------|----------|
| 实施人员 | 部署单机，配置监控参数 |
| 运维人员 | 通过总端查看全局健康状态 |
| 客户方管理人员 | 通过总端了解系统运行情况 |
