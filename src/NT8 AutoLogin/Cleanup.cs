using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NT8AutoLogin
{
    internal enum CleanGroup { Cache, Logs, History }

    // The UI selects existing items. Labels and user input never become file paths.
    internal sealed class CleanItem
    {
        private readonly string _zh, _en;
        internal string Folder { get; }
        internal CleanGroup Group { get; }
        internal string Label => Ui.Pick(_zh, _en);

        private CleanItem(string folder, CleanGroup group, string zh, string en)
        {
            Folder = folder;
            Group = group;
            _zh = zh;
            _en = en;
        }

        // Preserve the original CLI order, independent of the layout of the page.
        internal static IReadOnlyList<CleanItem> All { get; } = Array.AsReadOnly(new[]
        {
            new CleanItem("cache", CleanGroup.Cache, "应用缓存", "Application cache"),
            new CleanItem(@"db\cache", CleanGroup.Cache, "数据库缓存", "Database cache"),
            new CleanItem(@"db\day", CleanGroup.History, "日线数据", "Daily data"),
            new CleanItem(@"db\minute", CleanGroup.History, "分钟数据", "Minute data"),
            new CleanItem(@"db\tick", CleanGroup.History, "逐笔数据 (Tick)", "Tick data"),
            new CleanItem("tmp", CleanGroup.Cache, "临时文件", "Temporary files"),
            new CleanItem("trace", CleanGroup.Logs, "跟踪日志", "Trace logs"),
            new CleanItem("log", CleanGroup.Logs, "运行日志", "Application logs")
        });
    }

    internal static class Cleanup
    {
        internal static void Execute(string root, IReadOnlyCollection<CleanItem> selection,
            Func<bool> isRunning, Action<string> log)
        {
            if (selection == null || selection.Count == 0 || selection.Any(item => !CleanItem.All.Contains(item)))
                throw new ArgumentException(Ui.Pick("请选择要清除的数据。", "Select data to clear."));
            if (isRunning())
                throw new InvalidOperationException(Ui.CloseBeforeCleaning);

            string basePath = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            var items = selection.Distinct().ToArray();
            // Check every selected path before the first delete, including the shared db parent.
            RejectLink(basePath);
            foreach (var item in items)
            {
                string path = basePath;
                foreach (var part in item.Folder.Split(Path.DirectorySeparatorChar))
                {
                    path = Path.GetFullPath(Path.Combine(path, part));
                    if (!path.StartsWith(basePath, StringComparison.OrdinalIgnoreCase))
                        throw new IOException(Ui.Pick("目录超出清理范围。", "Folder outside the cleanup location."));
                    RejectLink(path);
                }
            }

            foreach (var item in items)
            {
                string path = Path.Combine(basePath, item.Folder);
                try
                {
                    if (Directory.Exists(path))
                        Directory.Delete(path, true);
                    Directory.CreateDirectory(path);
                    log?.Invoke(Ui.Pick($"已清除{item.Label}。", $"Cleared {item.Label}."));
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    throw new IOException(Ui.Pick($"未能清除{item.Label}。", $"Could not clear {item.Label}.") + " " + ex.Message, ex);
                }
            }
        }

        private static void RejectLink(string path)
        {
            if (Directory.Exists(path) && (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                throw new IOException(Ui.Pick("清理路径包含目录链接，已停止。", "Cleanup stopped at a linked folder."));
        }
    }
}
