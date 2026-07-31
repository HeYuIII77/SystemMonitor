namespace SystemMonitor.Manager;

partial class DatabaseTargetForm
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

    private void InitializeComponent()
    {
        this.SuspendLayout();

        var lblName = new Label { Text = "名称:", Location = new Point(20, 20), AutoSize = true };
        this.txtName = new TextBox { Location = new Point(100, 17), Width = 200 };

        var lblType = new Label { Text = "数据库类型:", Location = new Point(20, 50), AutoSize = true };
        this.cmbDatabaseType = new ComboBox { Location = new Point(100, 47), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
        this.cmbDatabaseType.Items.AddRange(new object[] { "SQL Server", "MySQL", "Oracle" });
        this.cmbDatabaseType.SelectedIndex = 0;
        this.cmbDatabaseType.SelectedIndexChanged += cmbDatabaseType_SelectedIndexChanged;

        var lblServer = new Label { Text = "服务器:", Location = new Point(20, 80), AutoSize = true };
        this.txtServer = new TextBox { Location = new Point(100, 77), Width = 200 };

        var lblPort = new Label { Text = "端口:", Location = new Point(20, 110), AutoSize = true };
        this.numPort = new NumericUpDown { Location = new Point(100, 107), Width = 80, Minimum = 1, Maximum = 65535, Value = 1433 };

        var lblUsername = new Label { Text = "账号:", Location = new Point(20, 140), AutoSize = true };
        this.txtUsername = new TextBox { Location = new Point(100, 137), Width = 200 };

        var lblPassword = new Label { Text = "密码:", Location = new Point(20, 170), AutoSize = true };
        this.txtPassword = new TextBox { Location = new Point(100, 167), Width = 200, PasswordChar = '*' };

        var lblCheckMode = new Label { Text = "检测方式:", Location = new Point(20, 200), AutoSize = true };
        this.cmbCheckMode = new ComboBox { Location = new Point(100, 197), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
        this.cmbCheckMode.Items.AddRange(new object[] { "Database", "Port" });
        this.cmbCheckMode.SelectedIndex = 0;

        var lblInterval = new Label { Text = "周期(秒):", Location = new Point(20, 230), AutoSize = true };
        this.numInterval = new NumericUpDown { Location = new Point(100, 227), Width = 80, Minimum = 1, Maximum = 300, Value = 10 };

        this.btnOK = new Button { Text = "确定", Location = new Point(100, 270), Width = 80, DialogResult = DialogResult.OK };
        this.btnOK.Click += btnOK_Click;

        this.btnCancel = new Button { Text = "取消", Location = new Point(190, 270), Width = 80, DialogResult = DialogResult.Cancel };
        this.btnCancel.Click += btnCancel_Click;

        this.ClientSize = new Size(330, 320);
        this.Controls.AddRange(new Control[] {
            lblName, this.txtName,
            lblType, this.cmbDatabaseType,
            lblServer, this.txtServer,
            lblPort, this.numPort,
            lblUsername, this.txtUsername,
            lblPassword, this.txtPassword,
            lblCheckMode, this.cmbCheckMode,
            lblInterval, this.numInterval,
            this.btnOK, this.btnCancel
        });
        this.Text = "添加数据库检测目标";
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.AcceptButton = this.btnOK;
        this.CancelButton = this.btnCancel;

        this.ResumeLayout(false);
    }

    private TextBox txtName;
    private ComboBox cmbDatabaseType;
    private TextBox txtServer;
    private NumericUpDown numPort;
    private TextBox txtUsername;
    private TextBox txtPassword;
    private ComboBox cmbCheckMode;
    private NumericUpDown numInterval;
    private Button btnOK;
    private Button btnCancel;
}
