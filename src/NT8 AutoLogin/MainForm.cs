using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT8AutoLogin
{
    /// <summary>标准系统标题栏不变；客户区依次显示顶栏说明、左侧操作、右侧日志和路径设置。</summary>
    internal class MainForm : Form
    {
        private static readonly Color WindowBg = Color.FromArgb(240, 240, 240);
        private static readonly Color DividerColor = Color.FromArgb(221, 221, 221);
        private static readonly Color ButtonBg = Color.FromArgb(236, 236, 236);
        private static readonly Color ButtonHoverBg = Color.FromArgb(226, 226, 226);
        private static readonly Color ButtonPressBg = Color.FromArgb(218, 218, 218);
        private static readonly Color ButtonBorder = Color.FromArgb(187, 187, 187);
        private static readonly Color ButtonText = Color.FromArgb(26, 26, 26);
        private static readonly Color BandText = Color.FromArgb(26, 26, 26);
        private static readonly Color HintText = Color.FromArgb(77, 77, 77);
        private static readonly Color LogPaper = Color.White;
        private static readonly Color CardEdge = Color.FromArgb(187, 187, 187);

        private readonly TextBox _log = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = LogPaper,
            ForeColor = Color.FromArgb(28, 32, 34),
            Font = new Font("Microsoft YaHei UI", 9f),
            BorderStyle = BorderStyle.None,
            Dock = DockStyle.Fill,
        };

        private readonly Button _btnClean = new Button { Text = Ui.Clear };
        private readonly Button _btnLaunch = new Button { Text = Ui.Launch };
        private readonly Button _btnReset = new Button { Text = Ui.Reset };
        private readonly Button _btnBrowsePath = new Button { Text = Ui.Pick("浏览...", "Browse...") };
        private readonly Button _btnDefaultPath = new Button { Text = Ui.Pick("默认路径", "Default") };
        private readonly TextBox _ninjaPath = new TextBox
        {
            Text = Program.LoadPreferredNinjaExePathOrDefault(),
            Font = new Font("Microsoft YaHei UI", 9f),
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
        };

        private bool _busy;

        public MainForm()
        {
            SuspendLayout();
            Text = "NT8 AutoLogin V" + Ui.Version;
            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            DoubleBuffered = true;
            BackColor = WindowBg;
            Padding = new Padding(0);
            Font = new Font("Microsoft YaHei UI", 9f);

            const int topBarHeight = 34;
            const int buttonColumnWidth = 155;
            const int sectionInset = 14;
            const int contentColumnGap = sectionInset;
            const int buttonHeight = 40;
            const int buttonGap = 10;
            const int settingsInset = 16;
            const int settingsVerticalGap = 6;
            const int pathBottomGap = 12;

            StyleActionButton(_btnClean);
            StyleActionButton(_btnLaunch);
            StyleActionButton(_btnReset);
            StyleActionButton(_btnBrowsePath);
            StyleActionButton(_btnDefaultPath);
            _ninjaPath.Multiline = false;
            _ninjaPath.AutoSize = true;
            _ninjaPath.WordWrap = false;
            _ninjaPath.ScrollBars = ScrollBars.Horizontal;
            _ninjaPath.Dock = DockStyle.Fill;

            var topBarLabel = new Label
            {
                Text = Ui.Pick("NinjaTrader 8  ·  优先启动与自动登录  ·  清理本地数据",
                    "NinjaTrader 8  ·  Priority Launch & Auto Sign-In  ·  Clear Local Data"),
                UseMnemonic = false,
                ForeColor = BandText,
                Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
            };

            var topBar = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = WindowBg,
                Padding = new Padding(sectionInset, 0, sectionInset, 0),
                Margin = Padding.Empty,
            };
            topBar.Controls.Add(topBarLabel);

            var logCard = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = CardEdge,
                Padding = new Padding(1),
                Margin = Padding.Empty,
            };
            var logInner = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = LogPaper,
                Padding = new Padding(8, 8, 8, 8),
                Margin = Padding.Empty,
            };
            _log.AccessibleName = Ui.Pick("操作日志", "Activity log");
            logInner.Controls.Add(_log);
            logCard.Controls.Add(logInner);

            var btnStack = new BufferedTableLayout
            {
                Dock = DockStyle.Fill,
                BackColor = WindowBg,
                ColumnCount = 1,
                RowCount = 5,
                Padding = Padding.Empty,
                Margin = Padding.Empty,
            };
            btnStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            btnStack.RowStyles.Add(new RowStyle(SizeType.Absolute, buttonHeight));
            btnStack.RowStyles.Add(new RowStyle(SizeType.Absolute, buttonGap));
            btnStack.RowStyles.Add(new RowStyle(SizeType.Absolute, buttonHeight));
            btnStack.RowStyles.Add(new RowStyle(SizeType.Absolute, buttonGap));
            btnStack.RowStyles.Add(new RowStyle(SizeType.Absolute, buttonHeight));

            _btnClean.Dock = DockStyle.Fill;
            _btnLaunch.Dock = DockStyle.Fill;
            _btnReset.Dock = DockStyle.Fill;
            _btnClean.Margin = Padding.Empty;
            _btnLaunch.Margin = Padding.Empty;
            _btnReset.Margin = Padding.Empty;
            btnStack.Controls.Add(_btnLaunch, 0, 0);
            btnStack.Controls.Add(new BufferedPanel { Dock = DockStyle.Fill, BackColor = WindowBg, Margin = Padding.Empty }, 0, 1);
            btnStack.Controls.Add(_btnReset, 0, 2);
            btnStack.Controls.Add(new BufferedPanel { Dock = DockStyle.Fill, BackColor = WindowBg, Margin = Padding.Empty }, 0, 3);
            btnStack.Controls.Add(_btnClean, 0, 4);

            var contentTable = new BufferedTableLayout
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = WindowBg,
                Margin = Padding.Empty,
                Padding = new Padding(sectionInset),
            };
            contentTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, buttonColumnWidth));
            contentTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, contentColumnGap));
            contentTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            contentTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            contentTable.Controls.Add(btnStack, 0, 0);
            contentTable.Controls.Add(new BufferedPanel { BackColor = WindowBg, Dock = DockStyle.Fill, Margin = Padding.Empty }, 1, 0);
            contentTable.Controls.Add(logCard, 2, 0);

            const int sectionTitleHeight = 20;
            int pathBoxHeight = Math.Max(28, _ninjaPath.PreferredHeight + 2);

            var pathTitleRow = new BufferedTableLayout
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = WindowBg,
                Padding = Padding.Empty,
                Margin = Padding.Empty,
            };
            pathTitleRow.ColumnStyles.Clear();
            pathTitleRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pathTitleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            var pathTitle = MakeSectionTitle(Ui.Pick("主程序路径", "Main Executable Path"));
            pathTitle.AutoSize = true;
            var pathHint = MakeSectionHint("NinjaTrader.exe");
            pathHint.TextAlign = ContentAlignment.MiddleLeft;
            pathHint.Padding = Padding.Empty;
            pathTitleRow.Controls.Add(pathTitle, 0, 0);
            pathTitleRow.Controls.Add(pathHint, 1, 0);

            var pathBlock = new BufferedTableLayout
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 3,
                BackColor = WindowBg,
                Padding = Padding.Empty,
                Margin = Padding.Empty,
            };
            pathBlock.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            pathBlock.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82f));
            pathBlock.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82f));
            pathBlock.RowStyles.Add(new RowStyle(SizeType.Absolute, sectionTitleHeight));
            pathBlock.RowStyles.Add(new RowStyle(SizeType.Absolute, settingsVerticalGap));
            pathBlock.RowStyles.Add(new RowStyle(SizeType.Absolute, pathBoxHeight));
            pathBlock.Controls.Add(pathTitleRow, 0, 0);
            pathBlock.SetColumnSpan(pathTitleRow, 3);
            pathBlock.Controls.Add(new BufferedPanel { Dock = DockStyle.Fill, BackColor = WindowBg, Margin = Padding.Empty }, 0, 1);
            pathBlock.SetColumnSpan(pathBlock.GetControlFromPosition(0, 1), 3);
            pathBlock.Controls.Add(_btnBrowsePath, 1, 2);
            pathBlock.Controls.Add(_btnDefaultPath, 2, 2);

            _btnBrowsePath.Dock = DockStyle.Fill;
            _btnDefaultPath.Dock = DockStyle.Fill;
            _btnBrowsePath.Margin = new Padding(8, 0, 0, 0);
            _btnDefaultPath.Margin = new Padding(8, 0, 0, 0);

            var pathInputFrame = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = CardEdge,
                Padding = new Padding(1),
                Margin = Padding.Empty,
            };
            var pathInputLayout = new BufferedTableLayout
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.White,
                Padding = new Padding(3, 0, 3, 0),
                Margin = Padding.Empty,
            };
            pathInputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            pathInputLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            pathInputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, _ninjaPath.PreferredHeight));
            pathInputLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            _ninjaPath.Margin = Padding.Empty;
            pathInputLayout.Controls.Add(_ninjaPath, 0, 1);
            pathInputFrame.Controls.Add(pathInputLayout);
            pathBlock.Controls.Add(pathInputFrame, 0, 2);

            int pathSectionHeight = settingsVerticalGap + sectionTitleHeight + settingsVerticalGap + pathBoxHeight + pathBottomGap;
            var pathSection = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = WindowBg,
                Padding = new Padding(settingsInset, settingsVerticalGap, settingsInset, pathBottomGap),
                Margin = Padding.Empty,
            };
            pathSection.Controls.Add(pathBlock);

            int settingsHeight = pathSectionHeight;
            int contentHeight = buttonHeight * 3 + buttonGap * 2 + sectionInset * 2;
            var root = new BufferedTableLayout
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = WindowBg,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, topBarHeight));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, contentHeight));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, settingsHeight));
            root.Controls.Add(topBar, 0, 0);
            root.Controls.Add(new BufferedPanel { Dock = DockStyle.Fill, BackColor = DividerColor, Margin = Padding.Empty }, 0, 1);
            root.Controls.Add(contentTable, 0, 2);
            root.Controls.Add(new BufferedPanel { Dock = DockStyle.Fill, BackColor = DividerColor, Margin = Padding.Empty }, 0, 3);
            root.Controls.Add(pathSection, 0, 4);

            Controls.Add(root);
            ClientSize = new Size(580, topBarHeight + contentHeight + settingsHeight + 2);
            ResumeLayout(true);

            _ninjaPath.AccessibleName = pathTitle.Text;
            _ninjaPath.TabIndex = 0;
            _btnBrowsePath.TabIndex = 1;
            _btnDefaultPath.TabIndex = 2;
            _btnClean.Click += (_, __) => ShowCleanupPage(root);
            _btnLaunch.Click += (_, __) => RunLaunchAsync();
            _btnReset.Click += (_, __) => OnResetCredentials();
            _btnBrowsePath.Click += (_, __) => OnBrowsePath();
            _btnDefaultPath.Click += (_, __) => OnUseDefaultPath();

            AppendLog(Ui.Pick("准备就绪。点击「优先启动」登录 NinjaTrader。", "Ready. Select Priority Launch to sign in to NinjaTrader."));
            AppendLog(Ui.Pick("更换账号请点「重置」。清除数据前可以选择要清理的项目。", "Use Reset to switch accounts. Clear Data lets you choose what to remove."));
            LogSavedPathStatus();
        }

        internal static void StyleActionButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = ButtonBorder;
            b.BackColor = ButtonBg;
            b.ForeColor = ButtonText;
            b.Font = new Font("Microsoft YaHei UI", 9.75f, FontStyle.Regular);
            b.TextAlign = ContentAlignment.MiddleCenter;
            b.UseCompatibleTextRendering = true;
            b.Cursor = Cursors.Hand;
            b.TabStop = true;
            b.AutoSize = false;
            b.FlatAppearance.MouseOverBackColor = ButtonHoverBg;
            b.FlatAppearance.MouseDownBackColor = ButtonPressBg;
        }

        private static Label MakeSectionTitle(string text)
        {
            return new Label
            {
                Text = text,
                ForeColor = BandText,
                Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = WindowBg,
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false,
            };
        }

        private static Label MakeSectionHint(string text)
        {
            return new Label
            {
                Text = text,
                ForeColor = HintText,
                Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular),
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = WindowBg,
                TextAlign = ContentAlignment.MiddleRight,
                AutoEllipsis = true,
                UseMnemonic = false,
            };
        }

        private void OnResetCredentials()
        {
            if (_busy) return;
            try
            {
                Program.ClearSavedCredentials();
                AppendLog(Ui.Pick("已清除保存的登录信息。下次优先启动时请重新输入。", "Saved sign-in details cleared. Priority Launch will ask for them next time."));
            }
            catch (Exception ex)
            {
                AppendLog(Ui.Pick("重置失败。", "Reset failed. ") + ex.Message);
                MessageBox.Show(this, Ui.Pick("无法删除已保存的登录信息。\n", "Could not remove saved sign-in details.\n") + ex.Message, Ui.Reset, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AppendLog(string line)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => AppendLog(line)));
                return;
            }
            _log.AppendText(line + Environment.NewLine);
        }

        private void LogSavedPathStatus()
        {
            string savedPath;
            if (!Program.TryLoadPreferredNinjaExePath(out savedPath))
                return;

            if (File.Exists(savedPath))
                AppendLog(Ui.Pick("已加载上次使用的主程序路径。", "Loaded the last used program path."));
            else
                AppendLog(Ui.Pick("上次保存的路径无效，请重新选择或恢复默认路径。", "The saved path is unavailable. Browse for NinjaTrader.exe or select Default."));
        }

        private void OnBrowsePath()
        {
            if (_busy) return;

            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = Ui.Pick("选择 NinjaTrader.exe", "Select NinjaTrader.exe");
                dlg.Filter = Ui.Pick("NinjaTrader.exe|NinjaTrader.exe|可执行文件 (*.exe)|*.exe|所有文件 (*.*)|*.*",
                    "NinjaTrader.exe|NinjaTrader.exe|Programs (*.exe)|*.exe|All files (*.*)|*.*");
                dlg.CheckFileExists = true;
                dlg.Multiselect = false;
                dlg.FileName = "NinjaTrader.exe";

                string currentPath = _ninjaPath.Text.Trim();
                if (File.Exists(currentPath))
                {
                    dlg.InitialDirectory = Path.GetDirectoryName(currentPath);
                }

                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                _ninjaPath.Text = dlg.FileName;
                AppendLog(Ui.Pick("已选择 ", "Selected ") + dlg.FileName);
            }
        }

        private void OnUseDefaultPath()
        {
            if (_busy) return;
            _ninjaPath.Text = Program.DefaultNinjaExePath;
            AppendLog(Ui.Pick("已恢复默认主程序路径。", "Restored the default program path."));
        }

        private void SetBusy(bool busy)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SetBusy(busy)));
                return;
            }
            _busy = busy;
            _btnClean.Enabled = !busy;
            _btnLaunch.Enabled = !busy;
            _btnReset.Enabled = !busy;
            _btnBrowsePath.Enabled = !busy;
            _btnDefaultPath.Enabled = !busy;
            _ninjaPath.Enabled = !busy;
        }

        private void ShowCleanupPage(Control home)
        {
            if (_busy || !home.Visible) return;
            var page = new CleanupPage();
            void GoBack()
            {
                CancelButton = null;
                Controls.Remove(page);
                page.Dispose();
                home.Visible = true;
                _btnClean.Focus();
            }

            page.Cancel.Click += (_, __) => GoBack();
            page.Confirm.Click += async (_, __) =>
            {
                var items = page.Selection;
                if (items.Length == 0 || _busy) return;
                bool running;
                try
                {
                    running = Program.IsNinjaTraderRunning();
                }
                catch (Exception ex)
                {
                    string warning = Ui.Pick("无法检查 NinjaTrader 运行状态，已停止清理。", "Cannot check if NinjaTrader is running. Cleanup stopped.");
                    MessageBox.Show(this, warning + Environment.NewLine + ex.Message, Ui.Clear, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (running)
                {
                    MessageBox.Show(this, Ui.CloseBeforeCleaning, Ui.Clear, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                CancelButton = null;
                page.BeginCleaning();
                await RunCleanAsync(items);
                GoBack();
            };

            home.Visible = false;
            Controls.Add(page);
            CancelButton = page.Cancel;
            page.Cancel.DialogResult = DialogResult.None;
            page.SelectNextControl(null, true, true, true, false);
        }

        private async Task RunCleanAsync(IReadOnlyCollection<CleanItem> selection)
        {
            if (_busy) return;
            void WaitForCleanup(object sender, FormClosingEventArgs e)
            {
                if (e.CloseReason != CloseReason.UserClosing) return;
                e.Cancel = true;
                AppendLog(Ui.Pick("正在清理，请在完成后关闭窗口。", "Please wait for cleanup to finish before closing."));
            }
            SetBusy(true);
            FormClosing += WaitForCleanup;
            try
            {
                AppendLog(Ui.Pick("正在清除所选数据…", "Clearing selected data…"));
                await Task.Run(() => Program.RunNinjaClean(selection, AppendLog));
                AppendLog(Ui.Pick("清除完成。", "Cleanup complete."));
            }
            catch (Exception ex)
            {
                AppendLog(Ui.Pick("清理中止。", "Cleanup stopped. ") + ex.Message);
                MessageBox.Show(this, ex.Message, Ui.Pick("清除数据失败", "Cleanup failed"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                FormClosing -= WaitForCleanup;
                SetBusy(false);
            }
        }

        private void RunLaunchAsync()
        {
            if (_busy) return;
            string exe = _ninjaPath.Text.Trim();
            if (string.IsNullOrEmpty(exe) || !File.Exists(exe))
            {
                MessageBox.Show(this, Ui.InvalidPath, Ui.Launch, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (Program.IsNinjaTraderRunning())
            {
                string message = Ui.Pick("NinjaTrader 正在运行，请先关闭再优先启动。", "Close NinjaTrader before using Priority Launch.");
                AppendLog(message);
                MessageBox.Show(this, message, Ui.Launch, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetBusy(true);
            try
            {
                string user, pass;
                if (!Program.TryLoadCredentials(out user, out pass))
                {
                    using (var dlg = new CredentialsForm())
                    {
                        if (dlg.ShowDialog(this) != DialogResult.OK)
                        {
                            AppendLog(Ui.Pick("已取消，未保存登录信息。", "Canceled. No sign-in details were saved."));
                            return;
                        }
                        if (string.IsNullOrEmpty(dlg.Password))
                        {
                            MessageBox.Show(this, Ui.EmptyPassword, Ui.Launch, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        Program.SaveCredentials(dlg.Username, dlg.Password);
                        user = dlg.Username;
                        pass = dlg.Password;
                    }
                }

                AppendLog(Ui.Pick("正在以高优先级启动 NinjaTrader 并自动登录…", "Starting NinjaTrader with high priority and signing in…"));
                Program.LaunchNinjaTrader(user, pass, exe);
                Program.SavePreferredNinjaExePath(exe);
                AppendLog(Ui.Pick("已启动并提交登录信息。", "NinjaTrader started. Sign-in details submitted."));
                AppendLog(Ui.Pick("已保存当前主程序路径。", "Saved the program path."));
            }
            catch (Exception ex)
            {
                AppendLog(Ui.Pick("启动失败。", "Launch failed. ") + ex.Message);
                MessageBox.Show(this, ex.Message, Ui.Pick("优先启动失败", "Priority Launch failed"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private sealed class BufferedPanel : Panel
        {
            public BufferedPanel()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                UpdateStyles();
            }
        }

        private sealed class BufferedTableLayout : TableLayoutPanel
        {
            public BufferedTableLayout()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                UpdateStyles();
            }
        }
    }
}
