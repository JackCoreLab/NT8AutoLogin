using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Automation;
using System.Windows.Forms;

namespace NT8AutoLogin
{
    public class Program
    {
        public const string DefaultNinjaExePath = @"C:\Program Files\NinjaTrader 8\bin\NinjaTrader.exe";
        private const int ProcessStartTimeoutMs = 30000;
        private const int WindowReadyTimeoutMs = 30000;
        private static readonly string[] LoginButtonNames = { "登录", "Log In", "Login", "Sign In", "Sign in" };

        private sealed class LoginElements
        {
            public AutomationElement UserNameEdit { get; set; }
            public AutomationElement PasswordEdit { get; set; }
            public AutomationElement LoginButton { get; set; }
        }

        private static string GetAppDataFolder()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NT8 AutoLogin");
        }

        private static string GetCredentialPath()
        {
            return Path.Combine(GetAppDataFolder(), "credentials.dat");
        }

        private static string GetSettingsPath()
        {
            return Path.Combine(GetAppDataFolder(), "settings.ini");
        }

        /// <summary>删除本地已保存的登录凭据；下次「优先启动」将重新弹出录入。</summary>
        public static void ClearSavedCredentials()
        {
            string path = GetCredentialPath();
            if (File.Exists(path))
                File.Delete(path);
        }

        public static void SaveCredentials(string username, string password)
        {
            string path = GetCredentialPath();
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            byte[] usernameBytes = Encoding.UTF8.GetBytes(username ?? string.Empty);
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password ?? string.Empty);

            byte[] encryptedUsername = ProtectedData.Protect(usernameBytes, null, DataProtectionScope.CurrentUser);
            byte[] encryptedPassword = ProtectedData.Protect(passwordBytes, null, DataProtectionScope.CurrentUser);

            using (var fs = new FileStream(path, FileMode.Create))
            using (var writer = new BinaryWriter(fs))
            {
                writer.Write(encryptedUsername.Length);
                writer.Write(encryptedUsername);
                writer.Write(encryptedPassword.Length);
                writer.Write(encryptedPassword);
            }
        }

        public static bool TryLoadPreferredNinjaExePath(out string ninjaExe)
        {
            ninjaExe = string.Empty;
            string path = GetSettingsPath();
            if (!File.Exists(path))
                return false;

            try
            {
                const string prefix = "NinjaExePath=";
                foreach (string rawLine in File.ReadAllLines(path))
                {
                    string line = rawLine == null ? string.Empty : rawLine.Trim();
                    if (string.IsNullOrEmpty(line) || line.StartsWith("#") || line.StartsWith(";"))
                        continue;

                    if (!line.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                        continue;

                    string value = line.Substring(prefix.Length).Trim();
                    if (string.IsNullOrEmpty(value))
                        return false;

                    ninjaExe = value;
                    return true;
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }

            return false;
        }

        public static string LoadPreferredNinjaExePathOrDefault()
        {
            string ninjaExe;
            return TryLoadPreferredNinjaExePath(out ninjaExe) ? ninjaExe : DefaultNinjaExePath;
        }

        public static void SavePreferredNinjaExePath(string ninjaExe)
        {
            if (string.IsNullOrWhiteSpace(ninjaExe))
                throw new InvalidOperationException(Ui.InvalidPath);

            string path = GetSettingsPath();
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, "NinjaExePath=" + ninjaExe.Trim() + Environment.NewLine, Encoding.UTF8);
        }

        public static bool TryLoadCredentials(out string username, out string password)
        {
            username = string.Empty;
            password = string.Empty;
            string path = GetCredentialPath();
            if (!File.Exists(path))
                return false;

            try
            {
                using (var fs = new FileStream(path, FileMode.Open))
                using (var reader = new BinaryReader(fs))
                {
                    int usernameLen = reader.ReadInt32();
                    byte[] encryptedUsername = reader.ReadBytes(usernameLen);
                    int passwordLen = reader.ReadInt32();
                    byte[] encryptedPassword = reader.ReadBytes(passwordLen);

                    if (encryptedUsername.Length != usernameLen || encryptedPassword.Length != passwordLen)
                        return false;

                    byte[] usernameBytes = ProtectedData.Unprotect(encryptedUsername, null, DataProtectionScope.CurrentUser);
                    byte[] passwordBytes = ProtectedData.Unprotect(encryptedPassword, null, DataProtectionScope.CurrentUser);

                    username = Encoding.UTF8.GetString(usernameBytes);
                    password = Encoding.UTF8.GetString(passwordBytes);
                }
                return true;
            }
            catch (IOException)
            {
                TryDeleteCredentialFile(path);
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                TryDeleteCredentialFile(path);
                return false;
            }
            catch (CryptographicException)
            {
                TryDeleteCredentialFile(path);
                return false;
            }
            catch (ArgumentException)
            {
                TryDeleteCredentialFile(path);
                return false;
            }
        }

        // CLI keeps the original full list. The GUI passes only the reviewed items.
        public static void RunNinjaClean(Action<string> log) => RunNinjaClean(CleanItem.All, log);

        internal static void RunNinjaClean(IReadOnlyCollection<CleanItem> selection, Action<string> log)
        {
            string documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            if (string.IsNullOrWhiteSpace(documents))
                throw new IOException(Ui.Pick("找不到 Windows 文档目录。", "The Windows Documents folder is unavailable."));

            Cleanup.Execute(Path.Combine(documents, "NinjaTrader 8"), selection, IsNinjaTraderRunning, log);
        }

        public static void LaunchNinjaTrader(string userName, string passwd, string ninjaExe)
        {
            ValidateNinjaExecutable(ninjaExe);

            if (string.IsNullOrWhiteSpace(passwd))
                throw new InvalidOperationException(Ui.EmptyPassword);

            var startInfo = new ProcessStartInfo(ninjaExe) { UseShellExecute = true };
            Process ninjaProc = Process.Start(startInfo);
            if (ninjaProc == null)
                throw new InvalidOperationException(Ui.Pick("无法启动 NinjaTrader。", "NinjaTrader could not start."));

            WaitForProcessReady(ninjaProc, ProcessStartTimeoutMs);

            try { ninjaProc.PriorityClass = ProcessPriorityClass.High; } catch { }

            AutomationElement loginWindow = WaitForLoginWindow(ninjaProc, WindowReadyTimeoutMs);
            LoginElements elements = WaitForLoginElements(loginWindow, WindowReadyTimeoutMs);

            SetEditValue(elements.PasswordEdit, passwd, Ui.Pick("密码输入框", "password field"));

            if (!string.IsNullOrWhiteSpace(userName) && elements.UserNameEdit != null)
                SetEditValue(elements.UserNameEdit, userName, Ui.Pick("用户名输入框", "username field"));

            InvokeLoginButton(elements.LoginButton);
        }

        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                if (args.Length == 1 && string.Equals(args[0], "--reset", StringComparison.OrdinalIgnoreCase))
                    ClearSavedCredentials();

                // 命令行：NT8 AutoLogin.exe "用户" "密码" [可选 exe 路径] —— 先清除再启动并填密码
                if (args.Length >= 2)
                {
                    string userName = args[0];
                    string passwd = args[1];
                    string ninjaExe = args.Length >= 3 ? args[2] : DefaultNinjaExePath;
                    ValidateNinjaExecutable(ninjaExe);
                    RunNinjaClean(_ => { });
                    LaunchNinjaTrader(userName, passwd, ninjaExe);
                    return;
                }

                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                Environment.ExitCode = 1;
                if (args.Length >= 2)
                {
                    try { Console.Error.WriteLine(ex.Message); } catch { }
                    return;
                }

                MessageBox.Show(ex.Message, "NT8 AutoLogin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public static bool IsNinjaTraderRunning()
        {
            return Process.GetProcessesByName("NinjaTrader").Length > 0;
        }

        private static void ValidateNinjaExecutable(string ninjaExe)
        {
            if (string.IsNullOrWhiteSpace(ninjaExe))
                throw new InvalidOperationException(Ui.InvalidPath);

            if (!File.Exists(ninjaExe))
                throw new FileNotFoundException(Ui.Pick("找不到 NinjaTrader.exe，请检查路径。", "NinjaTrader.exe was not found. Check its path."), ninjaExe);
        }

        private static void WaitForProcessReady(Process process, int timeoutMs)
        {
            Stopwatch sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                process.Refresh();
                if (process.HasExited)
                    throw new InvalidOperationException(Ui.Pick("NinjaTrader 启动后立即退出，无法继续自动登录。", "NinjaTrader exited immediately after starting. Sign-in stopped."));

                try
                {
                    if (process.WaitForInputIdle(500))
                        return;
                }
                catch (InvalidOperationException)
                {
                    return;
                }

                Thread.Sleep(100);
            }

            throw new TimeoutException(Ui.Pick("等待 NinjaTrader 就绪超时。", "Timed out waiting for NinjaTrader to become ready."));
        }

        private static AutomationElement WaitForLoginWindow(Process process, int timeoutMs)
        {
            Stopwatch sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                process.Refresh();
                if (process.HasExited)
                    throw new InvalidOperationException(Ui.Pick("NinjaTrader 已退出，无法继续自动登录。", "NinjaTrader exited before sign-in finished."));

                IntPtr handle = process.MainWindowHandle;
                if (handle != IntPtr.Zero)
                {
                    try
                    {
                        AutomationElement root = AutomationElement.FromHandle(handle);
                        if (root != null)
                            return root;
                    }
                    catch (ElementNotAvailableException)
                    {
                    }
                    catch (InvalidOperationException)
                    {
                    }
                }

                Thread.Sleep(100);
            }

            throw new TimeoutException(Ui.Pick("等待 NinjaTrader 登录窗口出现超时。", "Timed out waiting for the NinjaTrader sign-in window."));
        }

        private static LoginElements WaitForLoginElements(AutomationElement loginWindow, int timeoutMs)
        {
            Stopwatch sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                try
                {
                    LoginElements elements = FindLoginElements(loginWindow);
                    if (elements.PasswordEdit != null && elements.LoginButton != null)
                        return elements;
                }
                catch (ElementNotAvailableException)
                {
                }

                Thread.Sleep(100);
            }

            throw new TimeoutException(Ui.Pick("无法识别 NinjaTrader 的密码框或登录按钮。", "Could not find the password field or sign-in button in NinjaTrader."));
        }

        private static LoginElements FindLoginElements(AutomationElement loginWindow)
        {
            var visibleEdits = FindFocusableElements(loginWindow, ControlType.Edit)
                .OrderBy(GetElementTop)
                .ThenBy(GetElementLeft)
                .ToList();

            var visibleButtons = FindFocusableElements(loginWindow, ControlType.Button)
                .OrderBy(GetElementTop)
                .ThenBy(GetElementLeft)
                .ToList();

            AutomationElement passwordEdit = visibleEdits.LastOrDefault();
            AutomationElement userNameEdit = visibleEdits.Count > 1 ? visibleEdits.First() : null;
            AutomationElement loginButton = FindLoginButton(visibleButtons, passwordEdit);

            return new LoginElements
            {
                UserNameEdit = userNameEdit,
                PasswordEdit = passwordEdit,
                LoginButton = loginButton,
            };
        }

        private static IEnumerable<AutomationElement> FindFocusableElements(AutomationElement root, ControlType controlType)
        {
            var condition = new AndCondition(
                new PropertyCondition(AutomationElement.ControlTypeProperty, controlType),
                new PropertyCondition(AutomationElement.IsEnabledProperty, true));

            return root.FindAll(TreeScope.Descendants, condition)
                .Cast<AutomationElement>()
                .Where(IsUsableElement);
        }

        private static AutomationElement FindLoginButton(IEnumerable<AutomationElement> buttons, AutomationElement passwordEdit)
        {
            var buttonList = buttons.ToList();
            foreach (string name in LoginButtonNames)
            {
                AutomationElement exact = buttonList.FirstOrDefault(b =>
                    string.Equals(b.Current.Name, name, StringComparison.OrdinalIgnoreCase));
                if (exact != null)
                    return exact;
            }

            foreach (string name in LoginButtonNames)
            {
                AutomationElement partial = buttonList.FirstOrDefault(b =>
                    !string.IsNullOrWhiteSpace(b.Current.Name) &&
                    b.Current.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0);
                if (partial != null)
                    return partial;
            }

            if (passwordEdit != null)
            {
                double passwordBottom = GetElementBottom(passwordEdit);
                AutomationElement belowPassword = buttonList.FirstOrDefault(b => GetElementTop(b) >= passwordBottom - 1);
                if (belowPassword != null)
                    return belowPassword;
            }

            return buttonList.FirstOrDefault();
        }

        private static bool IsUsableElement(AutomationElement element)
        {
            try
            {
                if (element.Current.IsOffscreen)
                    return false;

                System.Windows.Rect rect = element.Current.BoundingRectangle;
                return rect.Width > 1 && rect.Height > 1;
            }
            catch (ElementNotAvailableException)
            {
                return false;
            }
        }

        private static double GetElementTop(AutomationElement element)
        {
            try { return element.Current.BoundingRectangle.Top; } catch { return double.MaxValue; }
        }

        private static double GetElementLeft(AutomationElement element)
        {
            try { return element.Current.BoundingRectangle.Left; } catch { return double.MaxValue; }
        }

        private static double GetElementBottom(AutomationElement element)
        {
            try { return element.Current.BoundingRectangle.Bottom; } catch { return double.MaxValue; }
        }

        private static void SetEditValue(AutomationElement element, string value, string elementName)
        {
            if (element == null)
                throw new InvalidOperationException(Ui.Pick($"未找到{elementName}。", $"Could not find the {elementName}."));

            object valuePatternObj;
            if (!element.TryGetCurrentPattern(ValuePattern.Pattern, out valuePatternObj))
                throw new InvalidOperationException(Ui.Pick($"无法自动填写{elementName}。", $"Could not fill in the {elementName} automatically."));

            var valuePattern = (ValuePattern)valuePatternObj;
            valuePattern.SetValue(value ?? string.Empty);
        }

        private static void InvokeLoginButton(AutomationElement button)
        {
            if (button == null)
                throw new InvalidOperationException(Ui.Pick("未找到登录按钮。", "The sign-in button was not found."));

            object invokePatternObj;
            if (!button.TryGetCurrentPattern(InvokePattern.Pattern, out invokePatternObj))
                throw new InvalidOperationException(Ui.Pick("无法自动点击登录按钮。", "Could not activate the sign-in button automatically."));

            ((InvokePattern)invokePatternObj).Invoke();
        }

        private static void TryDeleteCredentialFile(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch { }
        }
    }
}
