using System.Diagnostics;
using System.ServiceProcess;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SystemMonitor.Core.Models;
using SystemMonitor.Core.Helpers;
using SystemMonitor.Storage;

namespace SystemMonitor.Manager;

public partial class Form1 : Form
{
    private MonitorDbContext _dbContext;
    private MonitorConfig _config;
    private System.Windows.Forms.Timer _statusTimer;

    // 服务名称
    private const string ServiceName = "SystemMonitor Service";

    public Form1()
    {
        InitializeComponent();
        _dbContext = new MonitorDbContext();
        _config = new MonitorConfig();
        _statusTimer = new System.Windows.Forms.Timer();
        _statusTimer.Interval = 5000; // 每5秒刷新状态
        _statusTimer.Tick += StatusTimer_Tick;

        LoadConfig();
        UpdateServiceStatus();
        _statusTimer.Start();

        // 切换到检测记录 Tab 时自动加载数据
        tabControl.SelectedIndexChanged += (s, e) =>
        {
            if (tabControl.SelectedTab == tabRecords)
                LoadRecords();
        };
    }

    /// <summary>
    /// 加载配置
    /// </summary>
    private async void LoadConfig()
    {
        try
        {
            _dbContext.Initialize();
            var configJson = await _dbContext.AppSettings
                .Where(s => s.Key == "MonitorConfig")
                .Select(s => s.Value)
                .FirstOrDefaultAsync();

            if (!string.IsNullOrEmpty(configJson))
            {
                _config = JsonSerializer.Deserialize<MonitorConfig>(configJson) ?? new MonitorConfig();
            }

            // 更新界面
            UpdateUI();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"加载配置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// 更新界面显示
    /// </summary>
    private void UpdateUI()
    {
        // 系统设置
        txtMachineName.Text = _config.MachineName;
        txtServerAddress.Text = _config.ServerAddress;
        chkEnablePush.Checked = _config.EnablePush;
        numCollectInterval.Value = _config.CollectIntervalSeconds;
        numNormalRetention.Value = _config.NormalDataRetentionDays;
        numExceptionRetention.Value = _config.ExceptionDataRetentionDays;

        // CPU 配置
        chkCpuEnabled.Checked = _config.Cpu.Enabled;
        numCpuThreshold.Value = (decimal)_config.Cpu.Threshold;
        numCpuDuration.Value = _config.Cpu.DurationSeconds;

        // 内存配置
        chkMemoryEnabled.Checked = _config.Memory.Enabled;
        numMemoryThreshold.Value = (decimal)_config.Memory.Threshold;
        numMemoryDuration.Value = _config.Memory.DurationSeconds;

        // 硬盘配置
        chkDiskEnabled.Checked = _config.Disk.Enabled;

        // GPU 配置
        chkGpuEnabled.Checked = _config.Gpu.Enabled;

        // 网络检测配置
        chkNetworkEnabled.Checked = _config.NetworkCheck.Enabled;
        UpdateNetworkTargetsList();

        // 数据库检测配置
        chkDatabaseEnabled.Checked = _config.DatabaseCheck.Enabled;
        UpdateDatabaseTargetsList();
    }

    /// <summary>
    /// 更新网络检测目标列表
    /// </summary>
    private void UpdateNetworkTargetsList()
    {
        lstNetworkTargets.Items.Clear();
        foreach (var target in _config.NetworkCheck.Targets)
        {
            lstNetworkTargets.Items.Add($"{target.Name} ({target.Ip}:{target.Port})");
        }
    }

    /// <summary>
    /// 更新数据库检测目标列表
    /// </summary>
    private void UpdateDatabaseTargetsList()
    {
        lstDatabaseTargets.Items.Clear();
        foreach (var target in _config.DatabaseCheck.Targets)
        {
            lstDatabaseTargets.Items.Add($"{target.Name} - {target.DatabaseType} ({target.Server}:{target.Port})");
        }
    }

    /// <summary>
    /// 保存配置
    /// </summary>
    private async void SaveConfig()
    {
        try
        {
            // 从界面读取配置
            _config.MachineName = txtMachineName.Text;
            _config.ServerAddress = txtServerAddress.Text;
            _config.EnablePush = chkEnablePush.Checked;
            _config.CollectIntervalSeconds = (int)numCollectInterval.Value;
            _config.NormalDataRetentionDays = (int)numNormalRetention.Value;
            _config.ExceptionDataRetentionDays = (int)numExceptionRetention.Value;

            _config.Cpu.Enabled = chkCpuEnabled.Checked;
            _config.Cpu.Threshold = (float)numCpuThreshold.Value;
            _config.Cpu.DurationSeconds = (int)numCpuDuration.Value;

            _config.Memory.Enabled = chkMemoryEnabled.Checked;
            _config.Memory.Threshold = (float)numMemoryThreshold.Value;
            _config.Memory.DurationSeconds = (int)numMemoryDuration.Value;

            _config.Disk.Enabled = chkDiskEnabled.Checked;
            _config.Gpu.Enabled = chkGpuEnabled.Checked;

            _config.NetworkCheck.Enabled = chkNetworkEnabled.Checked;
            _config.DatabaseCheck.Enabled = chkDatabaseEnabled.Checked;

            // 序列化并保存
            var configJson = JsonSerializer.Serialize(_config);
            var setting = await _dbContext.AppSettings
                .FirstOrDefaultAsync(s => s.Key == "MonitorConfig");

            if (setting == null)
            {
                setting = new AppSetting
                {
                    Key = "MonitorConfig",
                    Value = configJson,
                    Description = "监控配置"
                };
                _dbContext.AppSettings.Add(setting);
            }
            else
            {
                setting.Value = configJson;
            }

            await _dbContext.SaveChangesAsync();
            MessageBox.Show("配置已保存，请重启服务使配置生效。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"保存配置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// 更新服务状态
    /// </summary>
    private void UpdateServiceStatus()
    {
        try
        {
            using var sc = new ServiceController(ServiceName);
            var status = sc.Status;
            lblServiceStatus.Text = status switch
            {
                ServiceControllerStatus.Running => "运行中",
                ServiceControllerStatus.Stopped => "已停止",
                ServiceControllerStatus.StartPending => "启动中...",
                ServiceControllerStatus.StopPending => "停止中...",
                _ => status.ToString()
            };

            lblServiceStatus.ForeColor = status == ServiceControllerStatus.Running
                ? System.Drawing.Color.Green
                : System.Drawing.Color.Red;

            btnInstall.Enabled = false;
            btnUninstall.Enabled = true;
            btnStart.Enabled = status == ServiceControllerStatus.Stopped;
            btnStop.Enabled = status == ServiceControllerStatus.Running;
            btnRestart.Enabled = status == ServiceControllerStatus.Running;

            // 服务已安装，显示独立运行提示
            lblServiceIndependent.Visible = true;
        }
        catch
        {
            lblServiceStatus.Text = "未安装";
            lblServiceStatus.ForeColor = System.Drawing.Color.Gray;
            btnInstall.Enabled = true;
            btnUninstall.Enabled = false;
            btnStart.Enabled = false;
            btnStop.Enabled = false;
            btnRestart.Enabled = false;

            // 服务未安装，隐藏提示
            lblServiceIndependent.Visible = false;
        }
    }

    /// <summary>
    /// 启动服务
    /// </summary>
    private async void btnStart_Click(object sender, EventArgs e)
    {
        try
        {
            btnStart.Enabled = false;
            btnStart.Text = "启动中...";

            using var sc = new ServiceController(ServiceName);
            sc.Start();
            await Task.Run(() => sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(30)));
            UpdateServiceStatus();
            MessageBox.Show("服务已启动，开始采集监控数据。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (InvalidOperationException)
        {
            MessageBox.Show("服务未安装，请先点击「安装服务」。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"启动服务失败: {ex.Message}\n\n如果是权限问题，请确保以管理员身份运行。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnStart.Text = "启动服务";
        }
    }

    /// <summary>
    /// 停止服务
    /// </summary>
    private void btnStop_Click(object sender, EventArgs e)
    {
        try
        {
            using var sc = new ServiceController(ServiceName);
            sc.Stop();
            sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(30));
            UpdateServiceStatus();
            MessageBox.Show("服务已停止", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"停止服务失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// 重启服务
    /// </summary>
    private void btnRestart_Click(object sender, EventArgs e)
    {
        try
        {
            using var sc = new ServiceController(ServiceName);
            sc.Stop();
            sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(30));
            sc.Start();
            sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(30));
            UpdateServiceStatus();
            MessageBox.Show("服务已重启", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"重启服务失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// 保存配置按钮
    /// </summary>
    private void btnSave_Click(object sender, EventArgs e)
    {
        SaveConfig();
    }

    /// <summary>
    /// 添加网络检测目标
    /// </summary>
    private void btnAddNetworkTarget_Click(object sender, EventArgs e)
    {
        using var form = new NetworkTargetForm();
        if (form.ShowDialog() == DialogResult.OK)
        {
            _config.NetworkCheck.Targets.Add(form.Target);
            UpdateNetworkTargetsList();
        }
    }

    /// <summary>
    /// 删除网络检测目标
    /// </summary>
    private void btnDeleteNetworkTarget_Click(object sender, EventArgs e)
    {
        if (lstNetworkTargets.SelectedIndex >= 0)
        {
            _config.NetworkCheck.Targets.RemoveAt(lstNetworkTargets.SelectedIndex);
            UpdateNetworkTargetsList();
        }
    }

    /// <summary>
    /// 添加数据库检测目标
    /// </summary>
    private void btnAddDatabaseTarget_Click(object sender, EventArgs e)
    {
        using var form = new DatabaseTargetForm();
        if (form.ShowDialog() == DialogResult.OK)
        {
            // 加密密码
            form.Target.Password = CryptoHelper.Encrypt(form.Target.Password);
            _config.DatabaseCheck.Targets.Add(form.Target);
            UpdateDatabaseTargetsList();
        }
    }

    /// <summary>
    /// 删除数据库检测目标
    /// </summary>
    private void btnDeleteDatabaseTarget_Click(object sender, EventArgs e)
    {
        if (lstDatabaseTargets.SelectedIndex >= 0)
        {
            _config.DatabaseCheck.Targets.RemoveAt(lstDatabaseTargets.SelectedIndex);
            UpdateDatabaseTargetsList();
        }
    }

    /// <summary>
    /// 定时刷新服务状态
    /// </summary>
    private void StatusTimer_Tick(object? sender, EventArgs e)
    {
        UpdateServiceStatus();
    }

    /// <summary>
    /// 获取服务 EXE 路径（按优先级搜索多个位置）
    /// </summary>
    private string GetServiceExePath()
    {
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        var candidates = new[]
        {
            // 1. 同目录（发布合并或手动复制）
            Path.Combine(baseDir, "SystemMonitor.Service.exe"),
            // 2. 子目录（post-build 复制）
            Path.Combine(baseDir, "SystemMonitor.Service", "SystemMonitor.Service.exe"),
            // 3. 兄弟目录（开发环境 bin 输出）
            Path.Combine(baseDir, "..", "SystemMonitor.Service", "SystemMonitor.Service.exe"),
            // 4. 解决方案根目录下的 Service 输出
            Path.Combine(baseDir, "..", "..", "..", "..", "SystemMonitor.Service", "bin", "Release", "net8.0-windows", "SystemMonitor.Service.exe"),
            Path.Combine(baseDir, "..", "..", "..", "..", "SystemMonitor.Service", "bin", "Debug", "net8.0-windows", "SystemMonitor.Service.exe"),
        };

        foreach (var path in candidates)
        {
            var fullPath = Path.GetFullPath(path);
            if (File.Exists(fullPath))
                return fullPath;
        }

        // 都找不到，返回最可能的路径（给用户看报错信息）
        return Path.Combine(baseDir, "SystemMonitor.Service", "SystemMonitor.Service.exe");
    }

    /// <summary>
    /// 安装服务
    /// </summary>
    private void btnInstall_Click(object sender, EventArgs e)
    {
        try
        {
            var exePath = GetServiceExePath();
            if (!File.Exists(exePath))
            {
                MessageBox.Show(
                    $"找不到服务程序:\n{exePath}\n\n请确认 Manager 目录下存在 SystemMonitor.Service 文件夹。",
                    "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnInstall.Enabled = false;
            btnInstall.Text = "安装中...";

            var psi = new ProcessStartInfo
            {
                FileName = "sc.exe",
                Arguments = $"create \"{ServiceName}\" binPath= \"{exePath}\" start= auto DisplayName= \"{ServiceName}\"",
                UseShellExecute = true,
                Verb = "runas",
                WindowStyle = ProcessWindowStyle.Hidden
            };

            var process = Process.Start(psi);
            var exited = process?.WaitForExit(10000) == true;

            if (exited && process?.ExitCode == 0)
            {
                // 设置服务描述
                var descPsi = new ProcessStartInfo
                {
                    FileName = "sc.exe",
                    Arguments = $"description \"{ServiceName}\" \"系统健康监控后台服务\"",
                    UseShellExecute = true,
                    Verb = "runas",
                    WindowStyle = ProcessWindowStyle.Hidden
                };
                Process.Start(descPsi)?.WaitForExit(5000);

                MessageBox.Show("服务安装成功！\n\n请点击「启动服务」按钮启动监控。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                var reason = !exited ? "操作超时（可能被 UAC 拒绝）" : $"错误码 {process?.ExitCode}";
                MessageBox.Show($"服务安装失败: {reason}\n\n请确保以管理员身份运行，并在 UAC 弹窗中点击「是」。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateServiceStatus();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"安装服务失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnInstall.Text = "安装服务";
        }
    }

    /// <summary>
    /// 卸载服务
    /// </summary>
    private void btnUninstall_Click(object sender, EventArgs e)
    {
        try
        {
            // 先尝试停止服务
            try
            {
                using var sc = new ServiceController(ServiceName);
                if (sc.Status != ServiceControllerStatus.Stopped)
                {
                    sc.Stop();
                    sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(15));
                }
            }
            catch
            {
                // 服务可能已经停止，忽略错误
            }

            var psi = new ProcessStartInfo
            {
                FileName = "sc.exe",
                Arguments = $"delete \"{ServiceName}\"",
                UseShellExecute = true,
                Verb = "runas",
                WindowStyle = ProcessWindowStyle.Hidden
            };

            var process = Process.Start(psi);
            process?.WaitForExit(10000);

            if (process?.ExitCode == 0)
            {
                MessageBox.Show("服务已卸载！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("服务卸载失败，请确保以管理员身份运行。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateServiceStatus();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"卸载服务失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// 导出配置
    /// </summary>
    private void btnExport_Click(object sender, EventArgs e)
    {
        try
        {
            using var dialog = new SaveFileDialog();
            dialog.Filter = "JSON 文件|*.json|所有文件|*.*";
            dialog.DefaultExt = "json";
            dialog.FileName = $"SystemMonitor_Config_{DateTime.Now:yyyyMMdd_HHmmss}.json";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                var configJson = JsonSerializer.Serialize(_config, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(dialog.FileName, configJson);
                MessageBox.Show($"配置已导出到:\n{dialog.FileName}", "导出成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"导出配置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// 导入配置
    /// </summary>
    private void btnImport_Click(object sender, EventArgs e)
    {
        try
        {
            using var dialog = new OpenFileDialog();
            dialog.Filter = "JSON 文件|*.json|所有文件|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                var configJson = File.ReadAllText(dialog.FileName);
                var importedConfig = JsonSerializer.Deserialize<MonitorConfig>(configJson);

                if (importedConfig != null)
                {
                    _config = importedConfig;
                    UpdateUI();
                    MessageBox.Show("配置已导入，请点击保存按钮使配置生效。", "导入成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("配置文件格式无效", "导入失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"导入配置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// 切换记录类型
    /// </summary>
    private void CmbRecordType_Changed(object? sender, EventArgs e)
    {
        UpdateFilterLabels();
        LoadRecords();
    }

    /// <summary>
    /// 切换筛选条件
    /// </summary>
    private void CmbRecordFilter_Changed(object? sender, EventArgs e)
    {
        LoadRecords();
    }

    /// <summary>
    /// 刷新按钮
    /// </summary>
    private void BtnRefreshRecords_Click(object? sender, EventArgs e)
    {
        LoadRecords();
    }

    /// <summary>
    /// 切换记录类型时，更新筛选下拉框的文字
    /// </summary>
    private void UpdateFilterLabels()
    {
        var isException = cmbRecordType.SelectedIndex == 2;
        cmbRecordFilter.Items.Clear();
        if (isException)
            cmbRecordFilter.Items.AddRange(new object[] { "全部", "仅 Error" });
        else
            cmbRecordFilter.Items.AddRange(new object[] { "全部", "仅失败" });
        cmbRecordFilter.SelectedIndex = 0;
    }

    /// <summary>
    /// 加载检测记录到表格
    /// </summary>
    private void LoadRecords()
    {
        try
        {
            var recordType = cmbRecordType.SelectedIndex; // 0=网络 1=数据库 2=异常
            var onlyFail = cmbRecordFilter.SelectedIndex == 1;

            dgvRecords.DataSource = null;
            dgvRecords.Columns.Clear();

            switch (recordType)
            {
                case 0: LoadNetworkRecords(onlyFail); break;
                case 1: LoadDatabaseRecords(onlyFail); break;
                case 2: LoadExceptionRecords(onlyFail); break;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"加载检测记录失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadNetworkRecords(bool onlyFail)
    {
        var query = _dbContext.NetworkCheckLogs
            .OrderByDescending(l => l.CreateTime)
            .AsQueryable();

        if (onlyFail)
            query = query.Where(l => l.Status == 0);

        var list = query.Take(200).ToList();
        dgvRecords.DataSource = list;

        if (dgvRecords.Columns.Count > 0)
        {
            if (dgvRecords.Columns["Id"] != null) dgvRecords.Columns["Id"]!.Visible = false;
            if (dgvRecords.Columns["Name"] != null) dgvRecords.Columns["Name"]!.HeaderText = "名称";
            if (dgvRecords.Columns["Ip"] != null) dgvRecords.Columns["Ip"]!.HeaderText = "IP";
            if (dgvRecords.Columns["Port"] != null) dgvRecords.Columns["Port"]!.HeaderText = "端口";
            if (dgvRecords.Columns["Status"] != null) dgvRecords.Columns["Status"]!.HeaderText = "状态";
            if (dgvRecords.Columns["Delay"] != null) dgvRecords.Columns["Delay"]!.HeaderText = "延迟(ms)";
            if (dgvRecords.Columns["ErrorMessage"] != null) dgvRecords.Columns["ErrorMessage"]!.HeaderText = "错误信息";
            if (dgvRecords.Columns["CreateTime"] != null)
            {
                dgvRecords.Columns["CreateTime"]!.HeaderText = "检测时间";
                dgvRecords.Columns["CreateTime"]!.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
            }
        }
    }

    private void LoadDatabaseRecords(bool onlyFail)
    {
        var query = _dbContext.DatabaseCheckLogs
            .OrderByDescending(l => l.CreateTime)
            .AsQueryable();

        if (onlyFail)
            query = query.Where(l => l.Status == 0);

        var list = query.Take(200).ToList();
        dgvRecords.DataSource = list;

        if (dgvRecords.Columns.Count > 0)
        {
            if (dgvRecords.Columns["Id"] != null) dgvRecords.Columns["Id"]!.Visible = false;
            if (dgvRecords.Columns["DatabaseType"] != null) dgvRecords.Columns["DatabaseType"]!.HeaderText = "类型";
            if (dgvRecords.Columns["Name"] != null) dgvRecords.Columns["Name"]!.HeaderText = "名称";
            if (dgvRecords.Columns["Server"] != null) dgvRecords.Columns["Server"]!.HeaderText = "服务器";
            if (dgvRecords.Columns["Status"] != null) dgvRecords.Columns["Status"]!.HeaderText = "状态";
            if (dgvRecords.Columns["Delay"] != null) dgvRecords.Columns["Delay"]!.HeaderText = "延迟(ms)";
            if (dgvRecords.Columns["ErrorMessage"] != null) dgvRecords.Columns["ErrorMessage"]!.HeaderText = "错误信息";
            if (dgvRecords.Columns["CreateTime"] != null)
            {
                dgvRecords.Columns["CreateTime"]!.HeaderText = "检测时间";
                dgvRecords.Columns["CreateTime"]!.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
            }
        }
    }

    private void LoadExceptionRecords(bool onlyError)
    {
        var query = _dbContext.ExceptionLogs
            .OrderByDescending(l => l.Time)
            .AsQueryable();

        if (onlyError)
            query = query.Where(l => l.Level == "Error");

        var list = query.Take(200).ToList();
        dgvRecords.DataSource = list;

        if (dgvRecords.Columns.Count > 0)
        {
            if (dgvRecords.Columns["Id"] != null) dgvRecords.Columns["Id"]!.Visible = false;
            if (dgvRecords.Columns["Time"] != null)
            {
                dgvRecords.Columns["Time"]!.HeaderText = "时间";
                dgvRecords.Columns["Time"]!.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
            }
            if (dgvRecords.Columns["Type"] != null) dgvRecords.Columns["Type"]!.HeaderText = "类型";
            if (dgvRecords.Columns["Level"] != null) dgvRecords.Columns["Level"]!.HeaderText = "级别";
            if (dgvRecords.Columns["Description"] != null) dgvRecords.Columns["Description"]!.HeaderText = "描述";
            if (dgvRecords.Columns["SnapshotPath"] != null) dgvRecords.Columns["SnapshotPath"]!.Visible = false;
        }
    }

    /// <summary>
    /// 关闭时弹窗确认：最小化到托盘 or 真正退出
    /// </summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;

            // 检查服务是否在运行
            var serviceRunning = false;
            try
            {
                using var sc = new ServiceController(ServiceName);
                serviceRunning = sc.Status == ServiceControllerStatus.Running;
            }
            catch { }

            var msg = serviceRunning
                ? "监控服务正在后台运行，关闭窗口不会影响服务。"
                : "确定要关闭配置端吗？";

            using var dlg = new Form
            {
                Text = "关闭确认",
                Size = new Size(400, 180),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false
            };

            var lbl = new Label
            {
                Text = msg,
                Location = new Point(20, 20),
                Size = new Size(350, 40),
            };

            var btnMinimize = new Button
            {
                Text = "最小化",
                Location = new Point(80, 80),
                Width = 100,
                Height = 35,
                DialogResult = DialogResult.Yes
            };

            var btnExit = new Button
            {
                Text = "退出",
                Location = new Point(200, 80),
                Width = 100,
                Height = 35,
                DialogResult = DialogResult.No
            };

            dlg.Controls.AddRange(new Control[] { lbl, btnMinimize, btnExit });
            dlg.AcceptButton = btnMinimize;
            dlg.CancelButton = btnExit;

            var result = dlg.ShowDialog();

            if (result == DialogResult.Yes)
            {
                HideToTray();
            }
            else if (result == DialogResult.No)
            {
                ExitApp();
            }
            return;
        }
        base.OnFormClosing(e);
    }

    /// <summary>
    /// 最小化到系统托盘
    /// </summary>
    private void HideToTray()
    {
        this.Hide();
        trayIcon.Visible = true;
        trayIcon.ShowBalloonTip(2000, "System Monitor", "配置管理已最小化到托盘，双击图标打开。", ToolTipIcon.Info);
    }

    /// <summary>
    /// 从托盘恢复窗口
    /// </summary>
    private void ShowFromTray()
    {
        this.Show();
        this.WindowState = FormWindowState.Normal;
        this.BringToFront();
        trayIcon.Visible = false;
    }

    /// <summary>
    /// 真正退出程序
    /// </summary>
    private void ExitApp()
    {
        trayIcon.Visible = false;
        trayIcon.Dispose();
        _statusTimer.Stop();
        _statusTimer.Dispose();
        Application.Exit();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        trayIcon.Visible = false;
        trayIcon.Dispose();
        _statusTimer.Stop();
        _statusTimer.Dispose();
        base.OnFormClosed(e);
    }
}
