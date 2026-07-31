using SystemMonitor.Core.Models;

namespace SystemMonitor.Manager;

/// <summary>
/// 网络检测目标添加/编辑窗体
/// </summary>
public partial class NetworkTargetForm : Form
{
    public NetworkTarget Target { get; private set; }

    public NetworkTargetForm()
    {
        InitializeComponent();
        Target = new NetworkTarget();
    }

    public NetworkTargetForm(NetworkTarget target) : this()
    {
        Target = target;
        txtName.Text = target.Name;
        txtIp.Text = target.Ip;
        numPort.Value = target.Port;
        numInterval.Value = target.IntervalSeconds;
    }

    private void btnOK_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("请输入名称", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtIp.Text))
        {
            MessageBox.Show("请输入 IP 地址", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Target = new NetworkTarget
        {
            Name = txtName.Text.Trim(),
            Ip = txtIp.Text.Trim(),
            Port = (int)numPort.Value,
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
}
