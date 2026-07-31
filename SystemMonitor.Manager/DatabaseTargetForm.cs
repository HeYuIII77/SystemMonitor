using SystemMonitor.Core.Models;

namespace SystemMonitor.Manager;

/// <summary>
/// 数据库检测目标添加/编辑窗体
/// </summary>
public partial class DatabaseTargetForm : Form
{
    public DatabaseTarget Target { get; private set; }

    public DatabaseTargetForm()
    {
        InitializeComponent();
        Target = new DatabaseTarget();
    }

    public DatabaseTargetForm(DatabaseTarget target) : this()
    {
        Target = target;
        txtName.Text = target.Name;
        cmbDatabaseType.SelectedItem = target.DatabaseType;
        txtServer.Text = target.Server;
        numPort.Value = target.Port;
        txtUsername.Text = target.Username;
        txtPassword.Text = target.Password;
        cmbCheckMode.SelectedItem = target.CheckMode;
        numInterval.Value = target.IntervalSeconds;
    }

    private void btnOK_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("请输入名称", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtServer.Text))
        {
            MessageBox.Show("请输入服务器地址", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Target = new DatabaseTarget
        {
            Name = txtName.Text.Trim(),
            DatabaseType = cmbDatabaseType.SelectedItem?.ToString() ?? "SQL Server",
            Server = txtServer.Text.Trim(),
            Port = (int)numPort.Value,
            Username = txtUsername.Text.Trim(),
            Password = txtPassword.Text,
            CheckMode = cmbCheckMode.SelectedItem?.ToString() ?? "Database",
            IntervalSeconds = (int)numInterval.Value
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void cmbDatabaseType_SelectedIndexChanged(object sender, EventArgs e)
    {
        // 根据数据库类型设置默认端口
        var type = cmbDatabaseType.SelectedItem?.ToString();
        numPort.Value = type switch
        {
            "SQL Server" => 1433,
            "MySQL" => 3306,
            "Oracle" => 1521,
            _ => 1433
        };
    }
}
