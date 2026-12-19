using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NT8AutoLogin
{
    internal sealed class CleanupPage : TableLayoutPanel
    {
        private readonly List<CheckBox> _options = new List<CheckBox>();
        private readonly Label _count = new Label { TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill };
        private readonly Label _hint = new Label { TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill };
        internal Button Cancel { get; } = new Button { Text = Ui.Cancel };
        internal Button Confirm { get; } = new Button { Text = Ui.Pick("确定清除", "Clear selected") };
        internal CleanItem[] Selection => _options.Where(c => c.Checked).Select(c => (CleanItem)c.Tag).ToArray();

        internal CleanupPage()
        {
            Font = new Font("Microsoft YaHei UI", 9f);
            Dock = DockStyle.Fill;
            Padding = new Padding(14, 0, 14, 12);
            Margin = Padding.Empty;
            ColumnCount = 3;
            RowCount = 4;
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            RowStyles.Add(new RowStyle(SizeType.Percent, 16));
            RowStyles.Add(new RowStyle(SizeType.Percent, 52));
            RowStyles.Add(new RowStyle(SizeType.Percent, 18));
            RowStyles.Add(new RowStyle(SizeType.Percent, 14));

            Controls.Add(new Label
            {
                Text = Ui.Clear, Font = new Font(Font, FontStyle.Bold),
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);
            Controls.Add(_count, 2, 0);

            var groups = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = new Padding(1),
                BackColor = SystemColors.ControlDark, ColumnCount = 3, RowCount = 1, TabIndex = 0
            };
            groups.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            AddGroup(groups, CleanGroup.Cache, Ui.Pick("缓存与临时文件", "Cache & temporary files"));
            AddGroup(groups, CleanGroup.Logs, Ui.Pick("诊断日志", "Diagnostic logs"));
            AddGroup(groups, CleanGroup.History, Ui.Pick("历史行情", "Market history"));
            Controls.Add(groups, 0, 1);
            SetColumnSpan(groups, 3);
            Controls.Add(_hint, 0, 2);
            SetColumnSpan(_hint, 3);

            MainForm.StyleActionButton(Cancel);
            MainForm.StyleActionButton(Confirm);
            Cancel.TabIndex = 1;
            Confirm.TabIndex = 2;
            Cancel.Dock = Confirm.Dock = DockStyle.Fill;
            Cancel.Margin = Confirm.Margin = Padding.Empty;
            Controls.Add(Cancel, 0, 3);
            Controls.Add(Confirm, 2, 3);
            UpdateSummary();
        }

        private void AddGroup(TableLayoutPanel parent, CleanGroup group, string title)
        {
            int column = parent.Controls.Count;
            parent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, column == 0 ? 36 : 32));
            var panel = new TableLayoutPanel
            {
                ColumnCount = 1, RowCount = 4, Dock = DockStyle.Fill, TabIndex = column,
                AccessibleRole = AccessibleRole.Grouping, AccessibleName = title,
                Margin = new Padding(column == 0 ? 0 : 1, 0, 0, 0), Padding = new Padding(12, 6, 6, 6),
                BackColor = SystemColors.Window, ForeColor = SystemColors.WindowText
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int row = 0; row < 4; row++)
                panel.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            panel.Controls.Add(new Label
            {
                Text = title, Font = new Font(Font, FontStyle.Bold), UseMnemonic = false,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty
            }, 0, 0);
            foreach (var item in CleanItem.All.Where(i => i.Group == group))
            {
                var box = new CheckBox
                {
                    Text = item.Label, Tag = item, Checked = true,
                    Margin = Padding.Empty, Dock = DockStyle.Fill, TabIndex = panel.Controls.Count
                };
                box.CheckedChanged += (_, __) => UpdateSummary();
                _options.Add(box);
                panel.Controls.Add(box, 0, panel.Controls.Count);
            }
            parent.Controls.Add(panel, column, 0);
        }

        private void UpdateSummary()
        {
            var selected = Selection;
            Confirm.Enabled = selected.Length > 0;
            _count.Text = Ui.Pick($"已选 {selected.Length} / {_options.Count} 项", $"{selected.Length} of {_options.Count} selected");
            bool history = selected.Any(item => item.Group == CleanGroup.History);
            _hint.ForeColor = history && !SystemInformation.HighContrast ? Color.FromArgb(155, 44, 18) : SystemColors.ControlText;
            _hint.Text = !Confirm.Enabled
                ? Ui.Pick("请至少选择一项。", "Select at least one item.")
                : history
                    ? Ui.Pick("已选择历史行情数据，清除后无法撤销，请提前备份。", "Market history selected. Deletion is permanent. Back up your data first.")
                    : Ui.Pick("仅清除已勾选的数据，未勾选的数据会保留。", "Only checked items will be cleared. Unchecked items will be kept.");
        }

        internal void BeginCleaning()
        {
            Confirm.Enabled = Cancel.Enabled = false;
            foreach (var box in _options) box.Enabled = false;
            _hint.ForeColor = SystemColors.ControlText;
            _hint.Text = Ui.Pick("正在清除所选数据，请稍候…", "Clearing selected data. Please wait…");
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            // Keep Enter from triggering deletion, even if the button has focus.
            if ((keyData & Keys.KeyCode) == Keys.Enter && Confirm.Focused) return true;
            return base.ProcessDialogKey(keyData);
        }
    }
}
