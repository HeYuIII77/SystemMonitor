# Design Decisions

## 2026-07-31

**Decision**: 使用 SQLite + 写入队列作为总端存储

**Reason**: 用户不想在总端配置数据库，SQLite 零配置，写入队列串行化解决并发问题

**Impact**: 总端无需安装数据库服务，部署简单

**Status**: Active

---

**Decision**: 单机主动推送数据到总端

**Reason**: 局域网环境，单机主动推送比总端拉取更简单

**Impact**: 单机需要配置总端地址，总端不在线时单机本地存储

**Status**: Active

---

**Decision**: Manager 和 Service 共享同一数据库文件

**Reason**: 最初各自使用 exe 目录下的数据库，导致配置不共享

**Impact**: 统一使用 C:\ProgramData\SystemMonitor\monitor.db

**Status**: Active

---

**Decision**: 使用具体类型代替 dynamic 接收 API 数据

**Reason**: ASP.NET Core 反序列化 dynamic 为 JsonElement，导致访问属性返回 null

**Impact**: API 请求模型使用具体类型 MetricsData、NetworkCheckData 等

**Status**: Active

---

**Decision**: 实时判断机器在线状态

**Reason**: 原先只在凌晨 2 点清理时更新状态，导致已离线的机器仍显示在线

**Impact**: 查询机器列表时动态计算，超过 2 分钟未上报视为离线

**Status**: Active

---

**Decision**: Manager 需要管理员权限运行

**Reason**: 控制 Windows 服务需要管理员权限

**Impact**: 添加 app.manifest 设置 requireAdministrator

**Status**: Active

---

**Decision**: bat 文件使用英文避免编码问题

**Reason**: Windows cmd 默认 GBK 编码，UTF-8 中文会乱码

**Impact**: 所有 bat 文件改为英文提示

**Status**: Active

---

**Decision**: CPU 使用率改用 PerformanceCounter 采集系统总 CPU

**Reason**: 原先用 Process.GetCurrentProcess() 只采集监控服务自身的 CPU，不是系统总 CPU

**Impact**: CpuCollector 改用 PerformanceCounter("Processor", "% Processor Time", "_Total")，WMI 作为降级方案

**Status**: Active

---

**Decision**: GPU 采集优先使用 nvidia-smi

**Reason**: WMI Win32_PerfFormattedData_GPUPerformanceCounters_GPUEngine 在很多系统上不可用

**Impact**: GpuCollector 改为 nvidia-smi 优先，WMI 降级

**Status**: Active

---

**Decision**: 单机启动时上报监控配置到总端

**Reason**: 总端需要知道单机配置了哪些监控项（网络检测、数据库检测等）

**Impact**: Worker 启动时 PushConfigToServerAsync，总端新增 MachineConfig 存储和查询 API

**Status**: Active

---

**Decision**: Dashboard 检测结果和监控配置分开展示

**Reason**: 配置展示的是"要检测什么"，结果展示的是"检测到什么"，两者用途不同

**Impact**: MachineDetail.razor 分为监控配置区域和检测结果表格两个独立区域

**Status**: Active

---

**Decision**: Dashboard 检测结果改为卡片式当前状态 + 断连记录

**Reason**: 不需要累加历史记录，只需显示每个目标的当前连通状态；断连记录单独展示方便排查

**Impact**: MachineDetail.razor 重构：状态卡片（按目标分组取最新）+ 断连表格（仅失败记录）

**Status**: Active

---

**Decision**: Manager 检测记录读本地 SQLite

**Reason**: 本地数据库已有 NetworkCheckLogs、DatabaseCheckLogs、ExceptionLogs 表，直接读取无需调 API

**Impact**: Manager 新增"检测记录"页签，直接查询 C:\ProgramData\SystemMonitor\monitor.db

**Status**: Active

---

**Decision**: Manager 关闭窗口最小化到托盘

**Reason**: 服务作为 Windows Service 独立运行，配置端关闭不影响服务；但用户习惯关闭窗口，需要区分"隐藏"和"退出"

**Impact**: 关闭按钮弹窗确认，最小化到托盘 or 真正退出；双击托盘恢复窗口

**Status**: Active

---

**Decision**: 自包含发布（Self-contained）

**Reason**: 现场机器可能没有 .NET 运行时，不想临时下载安装

**Impact**: 所有项目发布为 win-x64 自包含，体积增大（每个 ~100-260MB）但无需安装环境

**Status**: Active

---

**Decision**: API 支持可选 status 过滤参数

**Reason**: 状态卡片需要全部数据（显示绿色连通），断连记录只需要失败数据（Status==0），同一个 API 需要支持两种查询

**Impact**: Server API 新增 `status` 可选参数，不传返回全部，传 0 只返回失败；断连记录分页查询传 status=0

**Status**: Active

---

**Decision**: 断连记录分页展示

**Reason**: 断连记录会持续累积，需要翻页查看全部历史，不能只显示最近 20 条

**Impact**: Server API 返回 `{ items, total }` 分页格式，Dashboard 新增翻页 UI（每页 15 条）

**Status**: Active
