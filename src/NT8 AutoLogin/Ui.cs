using System.Globalization;

namespace NT8AutoLogin
{
    internal static class Ui
    {
        // Use the display language, independently of date, number or region settings.
        internal static string Pick(string zh, string en) =>
            CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh" ? zh : en;

        internal static string Version => typeof(Ui).Assembly.GetName().Version.ToString(2);
        internal static string Launch => Pick("优先启动", "Priority Launch");
        internal static string Reset => Pick("重置", "Reset");
        internal static string Clear => Pick("清除数据", "Clear Data");
        internal static string Cancel => Pick("取消", "Cancel");
        internal static string InvalidPath => Pick("请选择有效的 NinjaTrader.exe 文件。", "Select a valid NinjaTrader.exe file.");
        internal static string EmptyPassword => Pick("密码不能为空。", "Enter your password.");
        internal static string CloseBeforeCleaning => Pick("请先关闭 NinjaTrader，再清除数据。", "Close NinjaTrader before clearing data.");
    }
}
