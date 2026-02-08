using System;
using System.Windows.Forms;

namespace ClaudeCodeTestApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            InitializeData();
            AttachEvents();
        }

        private void InitializeData()
        {
            // チェックルール
            comboCheckRule.Items.Add("eCTDv3.2.2-jp");
            comboCheckRule.SelectedIndex = 0;

            // チェックパターン
            comboCheckPattern.Items.Add("1-LeafFile PreCheck");
            comboCheckPattern.SelectedIndex = 0;

            // 分類
            listCategory.Items.AddRange(new object[] {
                "PDFファイル", "ページ関連", "フォント関連",
                "しおり関連", "リンク関連", "画像関連", "その他"
            });
            listCategory.SelectedIndex = 0;

            // 項目
            AddCheckItem("ファイル名", "eCTD", true);
            AddCheckItem("フォルダー名", "eCTD", true);
            AddCheckItem("パス名", "eCTD", false);
            AddCheckItem("ファイルサイズ", "eCTD", true);
            AddCheckItem("ファイル作成日", "QC", false);
            AddCheckItem("ファイル更新日", "QC", false);
            AddCheckItem("ページ数", "QC", false);
            AddCheckItem("開始ページ", "QC", false);
            AddCheckItem("終了ページ", "QC", false);
            AddCheckItem("タグ付きPDF", "QC", false);
        }

        private void AddCheckItem(string name, string type, bool isChecked)
        {
            var item = new ListViewItem(name);
            item.SubItems.Add(type);
            item.SubItems.Add("");
            item.SubItems.Add("");
            item.Checked = isChecked;
            listViewItems.Items.Add(item);
        }

        private void AttachEvents()
        {
            buttonClose.Click += (s, e) => Close();

            // 対象ラジオボタン切り替え
            radioFolder.CheckedChanged += (s, e) => UpdateTargetState();
            radioFile.CheckedChanged += (s, e) => UpdateTargetState();
            radioCurrentFile.CheckedChanged += (s, e) => UpdateTargetState();

            // ページ範囲ラジオボタン切り替え
            radioPageSpecify.CheckedChanged += (s, e) =>
            {
                textPageStart.Enabled = radioPageSpecify.Checked;
                textPageEnd.Enabled = radioPageSpecify.Checked;
            };

            // 項目 すべて選択/クリア
            buttonItemSelectAll.Click += (s, e) => SetAllItemsChecked(true);
            buttonItemClearAll.Click += (s, e) => SetAllItemsChecked(false);

            // 参照ボタン
            buttonBrowseFolder.Click += (s, e) =>
            {
                using (var dialog = new FolderBrowserDialog())
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                        textFolderPath.Text = dialog.SelectedPath;
                }
            };

            buttonBrowseFile.Click += (s, e) =>
            {
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Filter = "PDF ファイル (*.pdf)|*.pdf|すべてのファイル (*.*)|*.*";
                    if (dialog.ShowDialog() == DialogResult.OK)
                        textFilePath.Text = dialog.FileName;
                }
            };

            buttonBrowseResult.Click += (s, e) =>
            {
                using (var dialog = new FolderBrowserDialog())
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                        textResultPath.Text = dialog.SelectedPath;
                }
            };

            buttonChangeFolder.Click += (s, e) =>
            {
                using (var dialog = new FolderBrowserDialog())
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                        textSettingFolder.Text = dialog.SelectedPath;
                }
            };
        }

        private void UpdateTargetState()
        {
            textFolderPath.Enabled = radioFolder.Checked;
            buttonBrowseFolder.Enabled = radioFolder.Checked;
            checkSubFolder.Enabled = radioFolder.Checked;

            textFilePath.Enabled = radioFile.Checked;
            buttonBrowseFile.Enabled = radioFile.Checked;
        }

        private void SetAllItemsChecked(bool isChecked)
        {
            foreach (ListViewItem item in listViewItems.Items)
            {
                item.Checked = isChecked;
            }
        }
    }
}
