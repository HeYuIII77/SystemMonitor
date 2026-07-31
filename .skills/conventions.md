# Coding Conventions

## 命名规范

- **命名空间**: `SystemMonitor.*`
- **类名**: PascalCase (如 `CpuCollector`, `MonitorDbContext`)
- **方法名**: PascalCase (如 `CollectAsync`, `GetMachinesAsync`)
- **私有字段**: _camelCase (如 `_cpuCollector`, `_config`)
- **属性**: PascalCase (如 `IsEnabled`, `MachineName`)
- **局部变量**: camelCase (如 `metric`, `configJson`)

## 代码风格

- 使用 `var` 当类型明显时
- 异步方法以 `Async` 结尾
- 接口以 `I` 开头 (如 `ICollector`, `IMetricRepository`)
- 使用 `///` XML 注释记录公共 API
- 使用 `//` 行注释记录实现细节

## 目录结构

- 每个项目一个命名空间
- Models 目录放数据模型
- Collectors 目录放采集器
- Services 目录放业务服务
- Controllers 目录放 API 控制器
- Repositories 目录放数据仓库

## 项目引用关系

- Core: 无依赖
- Storage: 引用 Core
- Service: 引用 Core, Storage
- Server: 引用 Core, Storage
- Dashboard: 引用 Core, Storage
- Manager: 引用 Core, Storage

## 数据库

- 使用 EF Core + SQLite
- 启用 WAL 模式提高并发性能
- 数据库路径: `C:\ProgramData\SystemMonitor\monitor.db`

## 通信

- HTTP POST 推送数据
- JSON 格式
- 端口: 5000 (API), 5001 (Dashboard)

## AI 回复规范

- 中文回复
- 结构清晰，使用表格和代码块
- 代码修改后提供编译验证
- 问题排查时提供具体步骤
