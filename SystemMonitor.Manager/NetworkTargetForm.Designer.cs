namespace SystemMonitor.Manager;

partial class NetworkTargetForm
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
        this.txtName = new TextBox { Location = new Point(80, 17), Width = 200 };

        var lblIp = new Label { Text = "IP:", Location = new Point(20, 50), AutoSize = true };
        this.txtIp = new TextBox { Location = new Point(80, 47), Width = 200 };

        var lblPort = new Label { Text = "端口:", Location = new Point(20, 80), AutoSize = true };
        this.numPort = new NumericUpDown { Location = new Point(80, 77), Width = 80, Minimum = 1, Maximum = 65535, Value = 1433 };

        var lblInterval = new Label { Text = "周期(秒):", Location = new Point(20, 110), AutoSize = true };
        this.numInterval = new NumericUpDown { Location = new Point(80, 107), Width = 80, Minimum = 1, Maximum = 300, Value = 10 };

        this.btnOK = new Button { Text = "确定", Location = new Point(80, 150), Width = 80, DialogResult = DialogResult.OK };
        this.btnOK.Click += btnOK_Click;

        this.btnCancel = new Button { Text = "取消", Location = new Point(170, 150), Width = 80, DialogResult = DialogResult.Cancel };
        this.btnCancel.Click += btnCancel_Click;

        this.ClientSize = new Size(310, 200);
        this.Controls.AddRange(new Control[] {
            lblName, this.txtName,
            lblIp, this.txtIp,
            lblPort, this.numPort,
            lblInterval, this.numInterval,
            this.btnOK, this.btnCancel
        });
        this.Text = "添加网络检测目标";
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.AcceptButton = this.btnOK;
        this.CancelButton = this.btnCancel;

        this.ResumeLayout(false);
    }

    private TextBox txtName;
    private TextBox txtIp;
    private NumericUpDown numPort;
    private NumericUpDown numInterval;
    private Button btnOK;
    private Button btnCancel;
}
