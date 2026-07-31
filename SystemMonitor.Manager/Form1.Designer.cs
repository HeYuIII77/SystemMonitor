namespace SystemMonitor.Manager;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.tabControl = new TabControl();
        this.tabSystem = new TabPage();
        this.tabCpu = new TabPage();
        this.tabMemory = new TabPage();
        this.tabHardware = new TabPage();
        this.tabNetwork = new TabPage();
        this.tabDatabase = new TabPage();
        this.tabService = new TabPage();
        this.tabRecords = new TabPage();

        this.SuspendLayout();

        // TabControl
        this.tabControl.Dock = DockStyle.Fill;
        this.tabControl.TabPages.AddRange(new TabPage[] {
            this.tabSystem, this.tabCpu, this.tabMemory,
            this.tabHardware, this.tabNetwork, this.tabDatabase, this.tabService, this.tabRecords
        });

        // ===== 系统设置 Tab =====
        this.tabSystem.Text = "系统设置";
        this.tabSystem.Padding = new Padding(10);

        var lblMachineName = new Label { Text = "机器名称:", Location = new Point(20, 20), AutoSize = true };
        this.txtMachineName = new TextBox { Location = new Point(120, 17), Width = 250 };

        var lblServerAddress = new Label { Text = "总端地址:", Location = new Point(20, 50), AutoSize = true };
        this.txtServerAddress = new TextBox { Location = new Point(120, 47), Width = 250 };

        this.chkEnablePush = new CheckBox { Text = "向总端上报数据", Location = new Point(120, 80), AutoSize = true };

        var lblCollectInterval = new Label { Text = "采集周期(秒):", Location = new Point(20, 110), AutoSize = true };
        this.numCollectInterval = new NumericUpDown { Location = new Point(120, 107), Width = 80, Minimum = 1, Maximum = 300, Value = 10 };

        var lblNormalRetention = new Label { Text = "正常数据保留(天):", Location = new Point(20, 140), AutoSize = true };
        this.numNormalRetention = new NumericUpDown { Location = new Point(140, 137), Width = 80, Minimum = 1, Maximum = 365, Value = 3 };

        var lblExceptionRetention = new Label { Text = "异常数据保留(天):", Location = new Point(20, 170), AutoSize = true };
        this.numExceptionRetention = new NumericUpDown { Location = new Point(140, 167), Width = 80, Minimum = 1, Maximum = 365, Value = 15 };

        this.tabSystem.Controls.AddRange(new Control[] {
            lblMachineName, this.txtMachineName,
            lblServerAddress, this.txtServerAddress,
            this.chkEnablePush,
            lblCollectInterval, this.numCollectInterval,
            lblNormalRetention, this.numNormalRetention,
            lblExceptionRetention, this.numExceptionRetention
        });

        // ===== CPU 配置 Tab =====
        this.tabCpu.Text = "CPU";
        this.tabCpu.Padding = new Padding(10);

        this.chkCpuEnabled = new CheckBox { Text = "启用 CPU 监控", Location = new Point(20, 20), AutoSize = true };

        var lblCpuThreshold = new Label { Text = "高占用阈值(%):", Location = new Point(20, 50), AutoSize = true };
        this.numCpuThreshold = new NumericUpDown { Location = new Point(140, 47), Width = 80, Minimum = 50, Maximum = 100, Value = 95, DecimalPlaces = 1 };

        var lblCpuDuration = new Label { Text = "持续时间(秒):", Location = new Point(20, 80), AutoSize = true };
        this.numCpuDuration = new NumericUpDown { Location = new Point(140, 77), Width = 80, Minimum = 10, Maximum = 3600, Value = 60 };

        this.tabCpu.Controls.AddRange(new Control[] {
            this.chkCpuEnabled, lblCpuThreshold, this.numCpuThreshold,
            lblCpuDuration, this.numCpuDuration
        });

        // ===== 内存配置 Tab =====
        this.tabMemory.Text = "内存";
        this.tabMemory.Padding = new Padding(10);

        this.chkMemoryEnabled = new CheckBox { Text = "启用内存监控", Location = new Point(20, 20), AutoSize = true };

        var lblMemoryThreshold = new Label { Text = "高占用阈值(%):", Location = new Point(20, 50), AutoSize = true };
        this.numMemoryThreshold = new NumericUpDown { Location = new Point(140, 47), Width = 80, Minimum = 50, Maximum = 100, Value = 90, DecimalPlaces = 1 };

        var lblMemoryDuration = new Label { Text = "持续时间(秒):", Location = new Point(20, 80), AutoSize = true };
        this.numMemoryDuration = new NumericUpDown { Location = new Point(140, 77), Width = 80, Minimum = 10, Maximum = 3600, Value = 300 };

        this.tabMemory.Controls.AddRange(new Control[] {
            this.chkMemoryEnabled, lblMemoryThreshold, this.numMemoryThreshold,
            lblMemoryDuration, this.numMemoryDuration
        });

        // ===== 硬件扩展 Tab =====
        this.tabHardware.Text = "硬件扩展";
        this.tabHardware.Padding = new Padding(10);

        this.chkDiskEnabled = new CheckBox { Text = "启用硬盘监控", Location = new Point(20, 20), AutoSize = true };
        this.chkGpuEnabled = new CheckBox { Text = "启用 GPU 监控", Location = new Point(20, 50), AutoSize = true };

        this.tabHardware.Controls.AddRange(new Control[] {
            this.chkDiskEnabled, this.chkGpuEnabled
        });

        // ===== 网络检测 Tab =====
        this.tabNetwork.Text = "网络检测";
        this.tabNetwork.Padding = new Padding(10);

        this.chkNetworkEnabled = new CheckBox { Text = "启用网络检测", Location = new Point(20, 20), AutoSize = true };

        this.lstNetworkTargets = new ListBox { Location = new Point(20, 50), Width = 400, Height = 200 };

        this.btnAddNetworkTarget = new Button { Text = "添加", Location = new Point(20, 260), Width = 80 };
        this.btnDeleteNetworkTarget = new Button { Text = "删除", Location = new Point(110, 260), Width = 80 };
        this.btnAddNetworkTarget.Click += btnAddNetworkTarget_Click;
        this.btnDeleteNetworkTarget.Click += btnDeleteNetworkTarget_Click;

        this.tabNetwork.Controls.AddRange(new Control[] {
            this.chkNetworkEnabled, this.lstNetworkTargets,
            this.btnAddNetworkTarget, this.btnDeleteNetworkTarget
        });

        // ===== 数据库检测 Tab =====
        this.tabDatabase.Text = "数据库检测";
        this.tabDatabase.Padding = new Padding(10);

        this.chkDatabaseEnabled = new CheckBox { Text = "启用数据库检测", Location = new Point(20, 20), AutoSize = true };

        this.lstDatabaseTargets = new ListBox { Location = new Point(20, 50), Width = 400, Height = 200 };

        this.btnAddDatabaseTarget = new Button { Text = "添加", Location = new Point(20, 260), Width = 80 };
        this.btnDeleteDatabaseTarget = new Button { Text = "删除", Location = new Point(110, 260), Width = 80 };
        this.btnAddDatabaseTarget.Click += btnAddDatabaseTarget_Click;
        this.btnDeleteDatabaseTarget.Click += btnDeleteDatabaseTarget_Click;

        this.tabDatabase.Controls.AddRange(new Control[] {
            this.chkDatabaseEnabled, this.lstDatabaseTargets,
            this.btnAddDatabaseTarget, this.btnDeleteDatabaseTarget
        });

        // ===== 服务控制 Tab =====
        this.tabService.Text = "服务控制";
        this.tabService.Padding = new Padding(10);

        var lblStatus = new Label { Text = "服务状态:", Location = new Point(20, 20), AutoSize = true };
        this.lblServiceStatus = new Label { Text = "未知", Location = new Point(100, 20), AutoSize = true, Font = new Font(Font.FontFamily, 12, FontStyle.Bold) };

        // 第一行：安装 / 卸载
        this.btnInstall = new Button { Text = "安装服务", Location = new Point(20, 60), Width = 100, Height = 35 };
        this.btnUninstall = new Button { Text = "卸载服务", Location = new Point(130, 60), Width = 100, Height = 35 };
        this.btnInstall.Click += btnInstall_Click;
        this.btnUninstall.Click += btnUninstall_Click;

        // 第二行：启动 / 停止 / 重启
        this.btnStart = new Button { Text = "启动服务", Location = new Point(20, 105), Width = 100, Height = 35 };
        this.btnStop = new Button { Text = "停止服务", Location = new Point(130, 105), Width = 100, Height = 35 };
        this.btnRestart = new Button { Text = "重启服务", Location = new Point(240, 105), Width = 100, Height = 35 };
        this.btnStart.Click += btnStart_Click;
        this.btnStop.Click += btnStop_Click;
        this.btnRestart.Click += btnRestart_Click;

        // 提示信息
        var lblTip = new Label
        {
            Text = "提示: 安装/卸载需要管理员权限，服务 EXE 路径自动检测。",
            Location = new Point(20, 155),
            AutoSize = true,
            ForeColor = Color.Gray
        };

        this.lblServiceIndependent = new Label
        {
            Text = "✅ 服务已安装为 Windows 服务，独立于配置端运行，关闭配置端不影响服务。",
            Location = new Point(20, 180),
            AutoSize = true,
            ForeColor = Color.FromArgb(46, 125, 50),
            Font = new Font(Font.FontFamily, 9, FontStyle.Bold),
            Visible = false
        };

        this.tabService.Controls.AddRange(new Control[] {
            lblStatus, this.lblServiceStatus,
            this.btnInstall, this.btnUninstall,
            this.btnStart, this.btnStop, this.btnRestart,
            lblTip, this.lblServiceIndependent
        });

        // ===== 导出/导入按钮 =====
        this.btnExport = new Button { Text = "导出配置", Location = new Point(20, 210), Width = 100 };
        this.btnExport.Click += btnExport_Click;

        this.btnImport = new Button { Text = "导入配置", Location = new Point(130, 210), Width = 100 };
        this.btnImport.Click += btnImport_Click;

        this.tabSystem.Controls.AddRange(new Control[] {
            this.btnExport, this.btnImport
        });

        // ===== 检测记录 Tab =====
        this.tabRecords.Text = "检测记录";
        this.tabRecords.Padding = new Padding(10);

        // 筛选区域
        var lblRecordType = new Label { Text = "记录类型:", Location = new Point(20, 15), AutoSize = true };
        this.cmbRecordType = new ComboBox
        {
            Location = new Point(90, 12),
            Width = 120,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        this.cmbRecordType.Items.AddRange(new object[] { "网络检测", "数据库检测", "异常记录" });
        this.cmbRecordType.SelectedIndex = 0;
        this.cmbRecordType.SelectedIndexChanged += CmbRecordType_Changed;

        var lblFilter = new Label { Text = "显示:", Location = new Point(230, 15), AutoSize = true };
        this.cmbRecordFilter = new ComboBox
        {
            Location = new Point(265, 12),
            Width = 100,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        this.cmbRecordFilter.Items.AddRange(new object[] { "全部", "仅失败" });
        this.cmbRecordFilter.SelectedIndex = 0;
        this.cmbRecordFilter.SelectedIndexChanged += CmbRecordFilter_Changed;

        this.btnRefreshRecords = new Button { Text = "刷新", Location = new Point(385, 10), Width = 70, Height = 28 };
        this.btnRefreshRecords.Click += BtnRefreshRecords_Click;

        // 数据表格
        this.dgvRecords = new DataGridView
        {
            Location = new Point(20, 50),
            Width = 440,
            Height = 320,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };

        this.tabRecords.Controls.AddRange(new Control[] {
            lblRecordType, this.cmbRecordType,
            lblFilter, this.cmbRecordFilter,
            this.btnRefreshRecords,
            this.dgvRecords
        });

        // ===== 底部保存按钮 =====
        this.btnSave = new Button { Text = "保存配置", Dock = DockStyle.Bottom, Height = 40 };
        this.btnSave.Click += btnSave_Click;

        // ===== 系统托盘 =====
        this.trayMenu = new ContextMenuStrip();
        this.trayMenu.Items.Add("打开主窗口", null, (s, e) => ShowFromTray());
        this.trayMenu.Items.Add(new ToolStripSeparator());
        this.trayMenu.Items.Add("退出", null, (s, e) => ExitApp());

        this.trayIcon = new NotifyIcon
        {
            Text = "System Monitor 配置管理",
            ContextMenuStrip = this.trayMenu,
            Visible = false
        };
        // 使用项目图标
        var iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.ico");
        this.trayIcon.Icon = File.Exists(iconPath) ? new Icon(iconPath) : SystemIcons.Application;
        this.trayIcon.DoubleClick += (s, e) => ShowFromTray();

        // ===== Form1 =====
        this.ClientSize = new Size(520, 490);
        this.Controls.Add(this.tabControl);
        this.Controls.Add(this.btnSave);
        this.Text = "System Monitor 配置管理";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        this.ResumeLayout(false);
    }

    #endregion

    private TabControl tabControl;
    private TabPage tabSystem;
    private TabPage tabCpu;
    private TabPage tabMemory;
    private TabPage tabHardware;
    private TabPage tabNetwork;
    private TabPage tabDatabase;
    private TabPage tabService;

    // 系统设置
    private TextBox txtMachineName;
    private TextBox txtServerAddress;
    private CheckBox chkEnablePush;
    private NumericUpDown numCollectInterval;
    private NumericUpDown numNormalRetention;
    private NumericUpDown numExceptionRetention;
    private Button btnExport;
    private Button btnImport;

    // CPU
    private CheckBox chkCpuEnabled;
    private NumericUpDown numCpuThreshold;
    private NumericUpDown numCpuDuration;

    // 内存
    private CheckBox chkMemoryEnabled;
    private NumericUpDown numMemoryThreshold;
    private NumericUpDown numMemoryDuration;

    // 硬件
    private CheckBox chkDiskEnabled;
    private CheckBox chkGpuEnabled;

    // 网络
    private CheckBox chkNetworkEnabled;
    private ListBox lstNetworkTargets;
    private Button btnAddNetworkTarget;
    private Button btnDeleteNetworkTarget;

    // 数据库
    private CheckBox chkDatabaseEnabled;
    private ListBox lstDatabaseTargets;
    private Button btnAddDatabaseTarget;
    private Button btnDeleteDatabaseTarget;

    // 服务控制
    private Label lblServiceStatus;
    private Label lblServiceIndependent;
    private Button btnInstall;
    private Button btnUninstall;
    private Button btnStart;
    private Button btnStop;
    private Button btnRestart;

    // 检测记录
    private TabPage tabRecords;
    private ComboBox cmbRecordType;
    private ComboBox cmbRecordFilter;
    private Button btnRefreshRecords;
    private DataGridView dgvRecords;

    // 保存
    private Button btnSave;

    // 系统托盘
    private NotifyIcon trayIcon;
    private ContextMenuStrip trayMenu;
}
