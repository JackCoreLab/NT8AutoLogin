using System;
using System.Drawing;
using System.Windows.Forms;

namespace NT8AutoLogin
{
    /// <summary>首次或重置后录入 NinjaTrader 账号密码（用户名仍由 NT 登录框记忆，此处仅保存备用）。</summary>
    internal sealed class CredentialsForm : Form
    {
        private readonly TextBox _user = new TextBox { Dock = DockStyle.Fill };
        private readonly TextBox _pass = new TextBox { UseSystemPasswordChar = true, Dock = DockStyle.Fill };

        internal string Username => _user.Text.Trim();
        internal string Password => _pass.Text;

        public CredentialsForm()
        {
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            Font = new Font("Microsoft YaHei UI", 9f);
            Text = Ui.Pick("填写登录信息", "Sign-in details");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(360, 128);
            Padding = new Padding(12);

            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            table.Controls.Add(new Label { Text = Ui.Pick("用户名（可选）", "Username (optional)"), AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 0);
            table.Controls.Add(_user, 1, 0);
            table.Controls.Add(new Label { Text = Ui.Pick("密码", "Password"), AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 1);
            table.Controls.Add(_pass, 1, 1);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 0),
            };
            var ok = new Button { Text = Ui.Pick("确定", "OK"), DialogResult = DialogResult.OK, AutoSize = true };
            var cancel = new Button { Text = Ui.Cancel, DialogResult = DialogResult.Cancel, AutoSize = true };
            buttons.Controls.Add(ok);
            buttons.Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;

            Controls.Add(table);
            Controls.Add(buttons);
            ResumeLayout(true);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _user.Focus();
        }
    }
}
