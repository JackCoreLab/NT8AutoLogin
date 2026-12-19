using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NT8AutoLogin
{
    internal static class ViewChecks
    {
        [STAThread]
        private static int Main(string[] args)
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                CleanupChecks.Run();
                Console.WriteLine("PASS: full list, subsets, single items, empty selection and running guard.");
                foreach (string culture in new[] { "zh-CN", "zh-TW", "zh-HK", "en-US", "de-DE" })
                {
                    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
                    bool chinese = culture.StartsWith("zh-", StringComparison.Ordinal);
                    CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(chinese ? "en-US" : "zh-CN");
                    string folder = args.Length == 1 && (culture == "zh-CN" || culture == "en-US") ? args[0] : null;
                    CheckWindow(chinese, folder);
                    Console.WriteLine("PASS: " + culture + " display language, navigation and selection.");
                }
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                return 1;
            }
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        private static IEnumerable<Control> Children(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;
                foreach (var nested in Children(child)) yield return nested;
            }
        }

        private static void ShowOffscreen(Form form)
        {
            form.ShowInTaskbar = false;
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-24000, -24000);
            form.Opacity = 0;
            form.Show();
            form.PerformLayout();
        }

        private static void Capture(Control content, string folder, string name)
        {
            if (folder == null) return;
            string path = Path.Combine(folder, name + ".png");
            using (var bitmap = new Bitmap(content.Width, content.Height, PixelFormat.Format24bppRgb))
            {
                content.DrawToBitmap(bitmap, new Rectangle(Point.Empty, content.Size));
                using (var file = File.Open(path, FileMode.CreateNew, FileAccess.Write))
                    bitmap.Save(file, ImageFormat.Png);
            }
        }

        private static void CheckWindow(bool chinese, string folder)
        {
            string suffix = chinese ? "-zh" : "-en";
            using (var form = new MainForm())
            {
                ShowOffscreen(form);
                var home = form.Controls.Cast<Control>().Single();
                var size = form.ClientSize;
                Require(home.Size == size && !Children(home).OfType<LinkLabel>().Any(), "Home layout mismatch.");
                var buttons = Children(home).OfType<Button>().ToArray();
                var clean = buttons.Single(b => b.Text == (chinese ? "清除数据" : "Clear Data"));
                Require(buttons.Length == 5 && buttons.All(b => b.TabStop), "Unexpected actions or tab order.");
                var path = Children(home).OfType<TextBox>().Single(b => !b.ReadOnly);
                var log = Children(home).OfType<TextBox>().Single(b => b.ReadOnly);
                string originalLog = log.Text;
                Capture(home, folder, "launcher" + suffix);
                path.Text = "test-path";
                Program.Submitted = null;
                Program.Calls = 0;
                clean.PerformClick();
                var page = form.Controls.OfType<CleanupPage>().Single();
                var boxes = Children(page).OfType<CheckBox>().ToArray();
                Require(!home.Visible && page.Visible && page.Size == size && size == form.ClientSize, "Unexpected page size.");
                Require(boxes.Length == 8 && boxes.All(b => b.Checked) && CleanItem.All.All(page.Selection.Contains), "Bad defaults.");
                Require(page.Confirm.Text == (chinese ? "确定清除" : "Clear selected") && page.Cancel.Text == Ui.Cancel, "Wrong actions.");
                Require(boxes.All(b => b.Visible && b.TabStop && b.PreferredSize.Width <= b.Width), "Checkbox does not fit.");
                Require(form.AcceptButton == null && form.CancelButton == page.Cancel, "Unsafe default button.");
                var warning = Children(page).OfType<Label>().Single(l => l.Text.Contains(chinese ? "无法撤销" : "permanent"));
                string warningText = warning.Text;
                Require(warning.PreferredSize.Width <= warning.Width, "Truncated warning.");
                Capture(page, folder, "cleanup" + suffix);
                foreach (var box in boxes.Where(b => ((CleanItem)b.Tag).Group == CleanGroup.History)) box.Checked = false;
                Require(page.Selection.Length == 5 && warning.Text != warningText, "History warning did not clear.");
                foreach (var box in boxes) box.Checked = false;
                Require(!page.Confirm.Enabled, "Empty selection accepted.");
                page.Confirm.PerformClick();
                boxes.Last().Checked = true;
                Require(page.Confirm.Enabled && page.Selection.Single().Group == CleanGroup.History && warning.Text == warningText, "History selection.");
                page.Confirm.Focus();
                PressKey(page.Confirm, Keys.Enter);
                Require(page.Confirm.Enabled && !page.IsDisposed && Program.Calls == 0, "Enter started cleanup.");
                PressKey(page.Confirm, Keys.Escape);
                Require(home.Visible && page.IsDisposed && form.ClientSize == size && form.CancelButton == null, "Escape failed.");
                Require(path.Text == "test-path" && log.Text == originalLog, "Home state lost.");
                clean.PerformClick();
                Require(form.Controls.OfType<CleanupPage>().Single().Selection.Length == 8, "Selection persisted.");
                form.CancelButton.PerformClick();
                Require(home.Visible && Program.Calls == 0, "Cancel started cleanup.");
                clean.PerformClick();
                CheckClearFlow(form, home, chinese);
                Console.WriteLine("Client " + size);
            }
            using (var credentials = new CredentialsForm())
            {
                ShowOffscreen(credentials);
                Capture(credentials, folder, "sign-in" + suffix);
                Require(credentials.Text == (chinese ? "填写登录信息" : "Sign-in details"), "Wrong dialog language.");
                Require(Children(credentials).OfType<TextBox>().Count(b => b.UseSystemPasswordChar) == 1, "Password field.");
            }
        }

        private static void PressKey(Control target, Keys key)
        {
            // Route a key only to the offscreen test control.
            const int WM_KEYDOWN = 0x100;
            var message = Message.Create(target.Handle, WM_KEYDOWN, (IntPtr)key, IntPtr.Zero);
            target.PreProcessMessage(ref message);
        }

        private static void CheckClearFlow(Form owner, Control home, bool fullSelection)
        {
            var page = owner.Controls.OfType<CleanupPage>().Single();
            if (!fullSelection)
                foreach (var box in Children(page).OfType<CheckBox>())
                    box.Checked = ((CleanItem)box.Tag).Group == CleanGroup.Logs;

            var expected = page.Selection;
            Require(expected.Length == (fullSelection ? 8 : 2), "Unexpected selection.");
            Program.ContinueCleanup.Reset();
            page.Confirm.PerformClick();
            Require(page.Visible && !home.Visible && !page.Confirm.Enabled && !page.Cancel.Enabled, "Busy actions.");
            Require(Children(page).OfType<CheckBox>().All(b => !b.Enabled), "Options unlocked during cleanup.");
            page.Confirm.PerformClick();
            owner.Close();
            Program.ContinueCleanup.Set();
            Require(!owner.IsDisposed, "Closed while cleanup was pending.");
            var timer = Stopwatch.StartNew();
            while (!home.Visible && timer.ElapsedMilliseconds < 5000)
                Application.DoEvents();
            Require(page.IsDisposed && home.Visible && Children(home).OfType<Button>().All(b => b.Enabled), "Did not return home.");
            Require(Program.Calls == 1 && Program.Submitted.SequenceEqual(expected), "Wrong cleanup request.");
            Require(Children(home).OfType<TextBox>().Single(b => b.ReadOnly).Text.Contains("Sample only"), "Missing cleanup log.");
            owner.Close();
            Require(owner.IsDisposed, "Close still blocked after cleanup.");
        }
    }

    // These tests cannot launch NT8, read or write account settings, or clean a live data folder.
    internal static class Program
    {
        public const string DefaultNinjaExePath = @"C:\Program Files\NinjaTrader 8\bin\NinjaTrader.exe";
        public static string LoadPreferredNinjaExePathOrDefault() => DefaultNinjaExePath;
        public static bool TryLoadPreferredNinjaExePath(out string path) { path = ""; return false; }
        public static bool IsNinjaTraderRunning() => false;
        public static void ClearSavedCredentials() => throw new NotSupportedException();
        public static bool TryLoadCredentials(out string u, out string p) => throw new NotSupportedException();
        public static void SaveCredentials(string u, string p) => throw new NotSupportedException();
        internal static IReadOnlyCollection<CleanItem> Submitted;
        internal static int Calls;
        internal static readonly System.Threading.ManualResetEventSlim ContinueCleanup = new System.Threading.ManualResetEventSlim();
        public static void RunNinjaClean(IReadOnlyCollection<CleanItem> items, Action<string> log)
        {
            System.Threading.Interlocked.Increment(ref Calls);
            ContinueCleanup.Wait(5000);
            Submitted = items;
            log("Sample only");
        }
        public static void LaunchNinjaTrader(string u, string p, string path) => throw new NotSupportedException();
        public static void SavePreferredNinjaExePath(string path) => throw new NotSupportedException();
    }
}
