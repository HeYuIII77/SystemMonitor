# System Monitor — 单机系统健康监控平台

面向开发人员、系统集成工程师、工业现场维护人员的轻量级监控系统，用于记录计算机运行状态、硬件性能异常、网络连通性以及数据库服务健康情况。

## 核心特性

- **CPU / 内存 / GPU / 硬盘** 实时采集，阈值告警 + 异常快照
- **网络连通性检测**（TCP 端口探测）
- **数据库健康检测**（SQL Server / MySQL / Oracle）
- **单机自治 + 总端汇聚**：单机独立运行，总端不在线时本地存储，恢复后自动补传
- **Web 监控大屏**：浏览器实时查看所有机器状态
- **零配置部署**：自包含发布，无需安装 .NET 运行时

## 架构

```
┌─────────────────────────────────────────────────────┐
│                  服务总端 (Server)                     │
│  ┌───────────┐   ┌───────────┐   ┌───────────────┐  │
│  │  API 服务  │   │ SQLite 存储│   │ Web Dashboard │  │
│  │  端口 5000 │   │ + 写入队列 │   │   端口 5001   │  │
│  └─────▲─────┘   └───────────┘   └───────────────┘  │
└────────┼─────────────────────────────────────────────┘
         │ HTTP (局域网)
┌────────┼─────────────────────────────────────────────┐
│  ┌─────┴─────┐   ┌───────────┐   ┌───────────────┐  │
│  │  监控服务  │   │ SQLite 本地│   │ Manager 配置端│  │
│  │  后台采集  │   │ 正常3天/异常15天│ │  WinForms   │  │
│  └───────────┘   └───────────┘   └───────────────┘  │
│                   单机 (× N 台)                       │
└─────────────────────────────────────────────────────┘
```

## 项目结构

```
SystemMonitor/
├── SystemMonitor.Core/           # 核心监控逻辑（采集器、数据模型、接口）
├── SystemMonitor.Storage/        # 数据存储层（EF Core + SQLite）
├── SystemMonitor.Service/        # Windows Service 后台监控服务
├── SystemMonitor.Server/         # 总端 API 服务
├── SystemMonitor.Dashboard/      # Blazor Web 监控大屏
├── SystemMonitor.Manager/        # WinForms 配置管理端
└── out/                          # 发布输出（自包含，无需 .NET 运行时）
    ├── Server/                   # 总端 API
    ├── Dashboard/                # Web 监控大屏
    └── Manager/                  # 配置端 + 服务
```

## 快速开始

### 环境要求

- Windows 10 / 11 / Server 2016+
- **无需安装 .NET**（已内置运行时）

### 1. 总端部署

在总端机器上同时运行两个程序：

```bash
cd Server
SystemMonitor.Server.exe          # API 服务，端口 5000

cd Dashboard
SystemMonitor.Dashboard.exe       # Web 监控大屏，端口 5001
```

浏览器访问 `http://总端IP:5001` 查看监控大屏。

### 2. 单机部署

在每台被监控的机器上，**以管理员身份运行**：

```bash
cd Manager
SystemMonitor.Manager.exe
```

操作步骤：
1. **系统设置** → 填写机器名称和总端地址（如 `http://192.168.1.100:5000`）
2. **配置采集项** → 勾选 CPU / 内存 / GPU / 硬盘
3. **配置检测目标** → 添加网络检测和数据库检测目标
4. **保存配置**
5. **服务控制** → 安装服务 → 启动服务

> 关闭配置端窗口会最小化到系统托盘，服务作为 Windows Service 独立运行，不受影响。双击托盘图标可恢复窗口。

### 3. 查看结果

打开浏览器访问总端 Dashboard，即可查看所有已连接机器的：
- 实时 CPU / 内存 / GPU / 硬盘使用率
- 网络连接状态（绿色连通 / 红色不连通）
- 数据库连接状态
- 异常记录和快照

## 技术栈

| 组件 | 技术 | 说明 |
|------|------|------|
| 核心逻辑 | .NET 8 Class Library | CPU/内存/GPU/硬盘/网络/数据库采集 |
| 单机服务 | .NET 8 Worker Service | Windows Service 后台运行 |
| 配置管理 | .NET 8 WinForms | 简单清晰，给实施人员用 |
| 总端 API | .NET 8 ASP.NET Core | 接收单机上报，提供查询接口 |
| Web 大屏 | .NET 8 Blazor Server | 仪表盘，给客户看 |
| 数据存储 | SQLite + WAL 模式 | 零配置，写入队列串行落盘 |

## 采集项

| 采集项 | 数据 | 采集方式 |
|--------|------|----------|
| CPU | 使用率、温度 | PerformanceCounter + WMI 降级 |
| 内存 | 使用率、已用/总量 | 系统 API |
| GPU | 使用率、温度 | nvidia-smi 优先，WMI 降级 |
| 硬盘 | 使用率 | DriveInfo |
| 网络 | 连通性、延迟 | TCP 端口探测 |
| 数据库 | 连通性、延迟、错误信息 | SQL 连接测试 |

## 功能特性

| 功能 | 说明 |
|------|------|
| 实时采集 | CPU / 内存 / GPU / 硬盘使用率，每 N 秒采集 |
| 阈值告警 | CPU / 内存超过阈值持续指定时间后触发异常 |
| 异常快照 | 触发异常时记录进程快照，便于排查 |
| 网络检测 | TCP 端口连通性探测，延迟测量 |
| 数据库检测 | SQL Server / MySQL / Oracle 连接测试 |
| 离线自治 | 总端不在线时单机继续运行，本地存储数据 |
| 数据补传 | 总端恢复后自动补传离线期间的数据 |
| 配置导出/导入 | JSON 格式，方便多台机器批量部署 |
| 系统托盘 | 配置端最小化到托盘，服务独立运行 |

## API 接口

| 接口 | 方法 | 说明 |
|------|------|------|
| `/api/report/metrics` | POST | 单机上报采集数据 |
| `/api/report/exceptions` | POST | 单机上报异常事件 |
| `/api/report/network` | POST | 单机上报网络检测结果 |
| `/api/report/database` | POST | 单机上报数据库检测结果 |
| `/api/report/config` | POST | 单机上报监控配置 |
| `/api/machines` | GET | 获取机器列表 |
| `/api/machines/{key}` | GET | 获取机器详情 |
| `/api/machines/{key}/trends` | GET | 获取趋势数据 |
| `/api/machines/{key}/exceptions` | GET | 获取异常记录 |
| `/api/machines/{key}/config` | GET | 获取监控配置 |
| `/api/machines/{key}/network-results` | GET | 获取网络检测结果 |
| `/api/machines/{key}/database-results` | GET | 获取数据库检测结果 |
| `/api/health` | GET | 健康检查 |

## 端口说明

| 端口 | 程序 | 用途 |
|------|------|------|
| 5000 | Server | API 服务，单机上报 + Dashboard 查询 |
| 5001 | Dashboard | Web 监控大屏，浏览器访问 |

## 数据存储

| 数据 | 路径 |
|------|------|
| 单机配置 + 本地数据 | `C:\ProgramData\SystemMonitor\monitor.db` |
| 总端数据 | `Server/Data/server.db` |

## 性能指标

| 指标 | 目标值 |
|------|--------|
| 单机 CPU 占用 | < 1% |
| 单机内存占用 | < 50 MB |
| 单次采集耗时 | < 50 ms |
| 总端支持单机数 | ≥ 50 台 |

## 常见问题

**Q: Manager 安装服务报错？**
确保以管理员身份运行，并在 UAC 弹窗中点击"是"。

**Q: Dashboard 看不到数据？**
检查 Server 是否在运行（端口 5000），检查单机服务是否已启动，检查防火墙是否放行 5000 端口。

**Q: 网络/数据库检测显示"不连通"？**
检查目标 IP 和端口是否正确，检查从被监控机器能否 ping 通目标。

**Q: 总端重启后数据丢失？**
不会。数据保存在 SQLite 文件中，重启不影响。

## 详细文档

- [使用说明](out/使用说明.md) — 部署和使用指南
- [开发规划与系统需求说明](开发规划与系统需求说明.md) — 设计文档
- [.skills/](.skills/) — 项目状态、开发历史、设计决策

## License

Internal use only.
