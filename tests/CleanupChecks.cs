using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NT8AutoLogin
{
    internal static class CleanupChecks
    {
        private static readonly string[] Folders =
        {
            "cache", @"db\cache", @"db\day", @"db\minute", @"db\tick", "tmp", "trace", "log"
        };

        internal static void Run()
        {
            var all = CleanItem.All;
            if (!all.Select(item => item.Folder).SequenceEqual(Folders))
                throw new Exception("Unexpected CLI cleanup folders or order.");

            Check(all);
            Check(all.Where(item => item.Group == CleanGroup.Cache).ToArray());
            Check(all.Where(item => item.Group != CleanGroup.History).ToArray());
            foreach (var item in all)
                Check(new[] { item });
            Check(Array.Empty<CleanItem>());
            Check(all, running: true);
        }

        private static void Check(IReadOnlyCollection<CleanItem> selection, bool running = false)
        {
            string temp = Path.GetFullPath(Path.GetTempPath());
            string root = Path.GetFullPath(Path.Combine(temp, "NT8-check-" + Guid.NewGuid().ToString("N")));
            if (!string.Equals(Path.GetDirectoryName(root).TrimEnd('\\'), temp.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)
                || Directory.Exists(root) || File.Exists(root))
                throw new IOException("Expected a new directory directly under the temporary folder.");

            var samples = Folders.Concat(new[] { @"db\replay" }).ToArray();
            Directory.CreateDirectory(root);
            try
            {
                foreach (string folder in samples)
                {
                    string path = Directory.CreateDirectory(Path.Combine(root, folder)).FullName;
                    File.WriteAllText(Path.Combine(path, "sample.txt"), folder);
                }

                Action execute = () => Cleanup.Execute(root, selection, () => running, _ => { });
                if (running)
                    ExpectFailure<InvalidOperationException>(execute);
                else if (selection.Count == 0)
                    ExpectFailure<ArgumentException>(execute);
                else
                    execute();

                foreach (string folder in samples)
                {
                    string path = Path.Combine(root, folder);
                    bool cleared = !running && selection.Any(item => item.Folder == folder);
                    if (cleared ? Directory.EnumerateFileSystemEntries(path).Any()
                                : File.ReadAllText(Path.Combine(path, "sample.txt")) != folder)
                        throw new Exception("Unexpected cleanup result for " + folder);
                }
            }
            finally
            {
                // Only remove the known fixtures. Unexpected files must never be deleted.
                foreach (string folder in samples)
                {
                    string path = Path.Combine(root, folder);
                    if (!Directory.Exists(path)) continue;
                    File.Delete(Path.Combine(path, "sample.txt"));
                    Directory.Delete(path);
                }
                string db = Path.Combine(root, "db");
                if (Directory.Exists(db)) Directory.Delete(db);
                if (Directory.Exists(root)) Directory.Delete(root);
            }
        }

        private static void ExpectFailure<T>(Action action) where T : Exception
        {
            try { action(); }
            catch (T) { return; }
            throw new Exception("Expected " + typeof(T).Name + " from cleanup.");
        }
    }
}
