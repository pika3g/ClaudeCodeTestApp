namespace ClaudeCodeTestApp
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ===== 設定フォルダーパス =====
            this.labelSettingFolder = new System.Windows.Forms.Label();
            this.labelSettingFolder.AutoSize = true;
            this.labelSettingFolder.Location = new System.Drawing.Point(12, 15);
            this.labelSettingFolder.Text = "設定フォルダーパス:";

            this.textSettingFolder = new System.Windows.Forms.TextBox();
            this.textSettingFolder.Location = new System.Drawing.Point(130, 12);
            this.textSettingFolder.Size = new System.Drawing.Size(430, 23);
            this.textSettingFolder.ReadOnly = true;
            this.textSettingFolder.Text = @"C:\Program Files (x86)\Adobe\Acrobat 2020\Acrobat\plug_ins\PharmaDoc LeafChecker";

            this.buttonChangeFolder = new System.Windows.Forms.Button();
            this.buttonChangeFolder.Location = new System.Drawing.Point(566, 11);
            this.buttonChangeFolder.Size = new System.Drawing.Size(55, 25);
            this.buttonChangeFolder.Text = "変更...";

            this.buttonResetFolder = new System.Windows.Forms.Button();
            this.buttonResetFolder.Location = new System.Drawing.Point(627, 11);
            this.buttonResetFolder.Size = new System.Drawing.Size(80, 25);
            this.buttonResetFolder.Text = "初期値に戻す";

            // ===== チェックルール =====
            this.labelCheckRule = new System.Windows.Forms.Label();
            this.labelCheckRule.AutoSize = true;
            this.labelCheckRule.Location = new System.Drawing.Point(12, 44);
            this.labelCheckRule.Text = "チェックルール:";

            this.comboCheckRule = new System.Windows.Forms.ComboBox();
            this.comboCheckRule.Location = new System.Drawing.Point(130, 41);
            this.comboCheckRule.Size = new System.Drawing.Size(430, 23);
            this.comboCheckRule.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // ===== チェックパターン =====
            this.labelCheckPattern = new System.Windows.Forms.Label();
            this.labelCheckPattern.AutoSize = true;
            this.labelCheckPattern.Location = new System.Drawing.Point(12, 73);
            this.labelCheckPattern.Text = "チェックパターン:";

            this.comboCheckPattern = new System.Windows.Forms.ComboBox();
            this.comboCheckPattern.Location = new System.Drawing.Point(130, 70);
            this.comboCheckPattern.Size = new System.Drawing.Size(510, 23);
            this.comboCheckPattern.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.buttonSavePattern = new System.Windows.Forms.Button();
            this.buttonSavePattern.Location = new System.Drawing.Point(648, 69);
            this.buttonSavePattern.Size = new System.Drawing.Size(60, 25);
            this.buttonSavePattern.Text = "保存...";

            // ===== 分類 (左リスト) =====
            this.labelCategory = new System.Windows.Forms.Label();
            this.labelCategory.AutoSize = true;
            this.labelCategory.Location = new System.Drawing.Point(12, 100);
            this.labelCategory.Text = "分類";

            this.listCategory = new System.Windows.Forms.ListBox();
            this.listCategory.Location = new System.Drawing.Point(12, 118);
            this.listCategory.Size = new System.Drawing.Size(100, 160);

            // ===== 項目 (右リストビュー) =====
            this.labelItems = new System.Windows.Forms.Label();
            this.labelItems.AutoSize = true;
            this.labelItems.Location = new System.Drawing.Point(118, 100);
            this.labelItems.Text = "項目";

            this.listViewItems = new System.Windows.Forms.ListView();
            this.listViewItems.Location = new System.Drawing.Point(118, 118);
            this.listViewItems.Size = new System.Drawing.Size(488, 160);
            this.listViewItems.View = System.Windows.Forms.View.Details;
            this.listViewItems.CheckBoxes = true;
            this.listViewItems.FullRowSelect = true;
            this.listViewItems.GridLines = true;

            this.colItemName = new System.Windows.Forms.ColumnHeader();
            this.colItemName.Text = "項目";
            this.colItemName.Width = 150;

            this.colItemType = new System.Windows.Forms.ColumnHeader();
            this.colItemType.Text = "種別";
            this.colItemType.Width = 80;

            this.colItemNote = new System.Windows.Forms.ColumnHeader();
            this.colItemNote.Text = "指摘/注釈";
            this.colItemNote.Width = 80;

            this.colItemLimit = new System.Windows.Forms.ColumnHeader();
            this.colItemLimit.Text = "上限数";
            this.colItemLimit.Width = 60;

            this.listViewItems.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colItemName, this.colItemType, this.colItemNote, this.colItemLimit
            });

            // ===== 項目 右側ボタン =====
            this.labelItemButtons = new System.Windows.Forms.Label();
            this.labelItemButtons.AutoSize = true;
            this.labelItemButtons.Location = new System.Drawing.Point(614, 100);
            this.labelItemButtons.Text = "項目";

            this.buttonItemSelectAll = new System.Windows.Forms.Button();
            this.buttonItemSelectAll.Location = new System.Drawing.Point(614, 118);
            this.buttonItemSelectAll.Size = new System.Drawing.Size(95, 25);
            this.buttonItemSelectAll.Text = "すべて選択";

            this.buttonItemClearAll = new System.Windows.Forms.Button();
            this.buttonItemClearAll.Location = new System.Drawing.Point(614, 148);
            this.buttonItemClearAll.Size = new System.Drawing.Size(95, 25);
            this.buttonItemClearAll.Text = "すべてクリア";

            this.labelNoteButtons = new System.Windows.Forms.Label();
            this.labelNoteButtons.AutoSize = true;
            this.labelNoteButtons.Location = new System.Drawing.Point(614, 185);
            this.labelNoteButtons.Text = "指摘/注釈";

            this.buttonNoteSelectAll = new System.Windows.Forms.Button();
            this.buttonNoteSelectAll.Location = new System.Drawing.Point(614, 203);
            this.buttonNoteSelectAll.Size = new System.Drawing.Size(95, 25);
            this.buttonNoteSelectAll.Text = "すべて選択";

            this.buttonNoteClearAll = new System.Windows.Forms.Button();
            this.buttonNoteClearAll.Location = new System.Drawing.Point(614, 233);
            this.buttonNoteClearAll.Size = new System.Drawing.Size(95, 25);
            this.buttonNoteClearAll.Text = "すべてクリア";

            // ===== 対象 =====
            this.labelTarget = new System.Windows.Forms.Label();
            this.labelTarget.AutoSize = true;
            this.labelTarget.Location = new System.Drawing.Point(12, 290);
            this.labelTarget.Text = "対象:";

            this.radioFolder = new System.Windows.Forms.RadioButton();
            this.radioFolder.AutoSize = true;
            this.radioFolder.Location = new System.Drawing.Point(55, 288);
            this.radioFolder.Text = "フォルダー";
            this.radioFolder.Checked = true;

            this.labelFolderPath = new System.Windows.Forms.Label();
            this.labelFolderPath.AutoSize = true;
            this.labelFolderPath.Location = new System.Drawing.Point(145, 290);
            this.labelFolderPath.Text = "パス:";

            this.textFolderPath = new System.Windows.Forms.TextBox();
            this.textFolderPath.Location = new System.Drawing.Point(175, 287);
            this.textFolderPath.Size = new System.Drawing.Size(430, 23);

            this.buttonBrowseFolder = new System.Windows.Forms.Button();
            this.buttonBrowseFolder.Location = new System.Drawing.Point(611, 286);
            this.buttonBrowseFolder.Size = new System.Drawing.Size(55, 25);
            this.buttonBrowseFolder.Text = "参照...";

            this.checkSubFolder = new System.Windows.Forms.CheckBox();
            this.checkSubFolder.AutoSize = true;
            this.checkSubFolder.Location = new System.Drawing.Point(55, 313);
            this.checkSubFolder.Text = "サブフォルダーも含める";
            this.checkSubFolder.Checked = true;

            this.radioFile = new System.Windows.Forms.RadioButton();
            this.radioFile.AutoSize = true;
            this.radioFile.Location = new System.Drawing.Point(55, 338);
            this.radioFile.Text = "ファイル";

            this.labelFilePath = new System.Windows.Forms.Label();
            this.labelFilePath.AutoSize = true;
            this.labelFilePath.Location = new System.Drawing.Point(145, 340);
            this.labelFilePath.Text = "パス:";

            this.textFilePath = new System.Windows.Forms.TextBox();
            this.textFilePath.Location = new System.Drawing.Point(175, 337);
            this.textFilePath.Size = new System.Drawing.Size(430, 23);
            this.textFilePath.Enabled = false;

            this.buttonBrowseFile = new System.Windows.Forms.Button();
            this.buttonBrowseFile.Location = new System.Drawing.Point(611, 336);
            this.buttonBrowseFile.Size = new System.Drawing.Size(55, 25);
            this.buttonBrowseFile.Text = "参照...";
            this.buttonBrowseFile.Enabled = false;

            this.radioCurrentFile = new System.Windows.Forms.RadioButton();
            this.radioCurrentFile.AutoSize = true;
            this.radioCurrentFile.Location = new System.Drawing.Point(55, 363);
            this.radioCurrentFile.Text = "現在のファイル";

            this.labelCurrentFilePath = new System.Windows.Forms.Label();
            this.labelCurrentFilePath.AutoSize = true;
            this.labelCurrentFilePath.Location = new System.Drawing.Point(145, 365);
            this.labelCurrentFilePath.Text = "パス:";

            this.textCurrentFilePath = new System.Windows.Forms.TextBox();
            this.textCurrentFilePath.Location = new System.Drawing.Point(175, 362);
            this.textCurrentFilePath.Size = new System.Drawing.Size(430, 23);
            this.textCurrentFilePath.Enabled = false;
            this.textCurrentFilePath.ReadOnly = true;

            // ===== ページ範囲 =====
            this.labelPageRange = new System.Windows.Forms.Label();
            this.labelPageRange.AutoSize = true;
            this.labelPageRange.Location = new System.Drawing.Point(12, 393);
            this.labelPageRange.Text = "ページ範囲:";

            this.radioAllPages = new System.Windows.Forms.RadioButton();
            this.radioAllPages.AutoSize = true;
            this.radioAllPages.Location = new System.Drawing.Point(100, 391);
            this.radioAllPages.Text = "すべて";
            this.radioAllPages.Checked = true;

            this.radioPageSpecify = new System.Windows.Forms.RadioButton();
            this.radioPageSpecify.AutoSize = true;
            this.radioPageSpecify.Location = new System.Drawing.Point(175, 391);
            this.radioPageSpecify.Text = "ページ指定";

            this.labelPageStart = new System.Windows.Forms.Label();
            this.labelPageStart.AutoSize = true;
            this.labelPageStart.Location = new System.Drawing.Point(270, 393);
            this.labelPageStart.Text = "開始:";

            this.textPageStart = new System.Windows.Forms.TextBox();
            this.textPageStart.Location = new System.Drawing.Point(305, 390);
            this.textPageStart.Size = new System.Drawing.Size(50, 23);
            this.textPageStart.Text = "1";
            this.textPageStart.Enabled = false;

            this.labelPageEnd = new System.Windows.Forms.Label();
            this.labelPageEnd.AutoSize = true;
            this.labelPageEnd.Location = new System.Drawing.Point(365, 393);
            this.labelPageEnd.Text = "終了:";

            this.textPageEnd = new System.Windows.Forms.TextBox();
            this.textPageEnd.Location = new System.Drawing.Point(400, 390);
            this.textPageEnd.Size = new System.Drawing.Size(50, 23);
            this.textPageEnd.Text = "1";
            this.textPageEnd.Enabled = false;

            // ===== 結果 =====
            this.labelResult = new System.Windows.Forms.Label();
            this.labelResult.AutoSize = true;
            this.labelResult.Location = new System.Drawing.Point(12, 423);
            this.labelResult.Text = "結果:";

            this.checkOutputSameFolder = new System.Windows.Forms.CheckBox();
            this.checkOutputSameFolder.AutoSize = true;
            this.checkOutputSameFolder.Location = new System.Drawing.Point(55, 421);
            this.checkOutputSameFolder.Text = "対象と同じフォルダーに出力する";

            this.labelResultPath = new System.Windows.Forms.Label();
            this.labelResultPath.AutoSize = true;
            this.labelResultPath.Location = new System.Drawing.Point(55, 448);
            this.labelResultPath.Text = "パス:";

            this.textResultPath = new System.Windows.Forms.TextBox();
            this.textResultPath.Location = new System.Drawing.Point(85, 445);
            this.textResultPath.Size = new System.Drawing.Size(520, 23);

            this.buttonBrowseResult = new System.Windows.Forms.Button();
            this.buttonBrowseResult.Location = new System.Drawing.Point(611, 444);
            this.buttonBrowseResult.Size = new System.Drawing.Size(55, 25);
            this.buttonBrowseResult.Text = "参照...";

            // ===== 下部ボタン =====
            this.buttonSettings = new System.Windows.Forms.Button();
            this.buttonSettings.Location = new System.Drawing.Point(12, 480);
            this.buttonSettings.Size = new System.Drawing.Size(65, 28);
            this.buttonSettings.Text = "設定...";

            this.buttonStartCheck = new System.Windows.Forms.Button();
            this.buttonStartCheck.Location = new System.Drawing.Point(530, 480);
            this.buttonStartCheck.Size = new System.Drawing.Size(85, 28);
            this.buttonStartCheck.Text = "チェック開始";

            this.buttonClose = new System.Windows.Forms.Button();
            this.buttonClose.Location = new System.Drawing.Point(621, 480);
            this.buttonClose.Size = new System.Drawing.Size(85, 28);
            this.buttonClose.Text = "閉じる";

            // ===== MainForm =====
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 520);
            this.Font = new System.Drawing.Font("Yu Gothic UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PharmaDoc LeafChecker";

            this.Controls.Add(this.labelSettingFolder);
            this.Controls.Add(this.textSettingFolder);
            this.Controls.Add(this.buttonChangeFolder);
            this.Controls.Add(this.buttonResetFolder);
            this.Controls.Add(this.labelCheckRule);
            this.Controls.Add(this.comboCheckRule);
            this.Controls.Add(this.labelCheckPattern);
            this.Controls.Add(this.comboCheckPattern);
            this.Controls.Add(this.buttonSavePattern);
            this.Controls.Add(this.labelCategory);
            this.Controls.Add(this.listCategory);
            this.Controls.Add(this.labelItems);
            this.Controls.Add(this.listViewItems);
            this.Controls.Add(this.labelItemButtons);
            this.Controls.Add(this.buttonItemSelectAll);
            this.Controls.Add(this.buttonItemClearAll);
            this.Controls.Add(this.labelNoteButtons);
            this.Controls.Add(this.buttonNoteSelectAll);
            this.Controls.Add(this.buttonNoteClearAll);
            this.Controls.Add(this.labelTarget);
            this.Controls.Add(this.radioFolder);
            this.Controls.Add(this.labelFolderPath);
            this.Controls.Add(this.textFolderPath);
            this.Controls.Add(this.buttonBrowseFolder);
            this.Controls.Add(this.checkSubFolder);
            this.Controls.Add(this.radioFile);
            this.Controls.Add(this.labelFilePath);
            this.Controls.Add(this.textFilePath);
            this.Controls.Add(this.buttonBrowseFile);
            this.Controls.Add(this.radioCurrentFile);
            this.Controls.Add(this.labelCurrentFilePath);
            this.Controls.Add(this.textCurrentFilePath);
            this.Controls.Add(this.labelPageRange);
            this.Controls.Add(this.radioAllPages);
            this.Controls.Add(this.radioPageSpecify);
            this.Controls.Add(this.labelPageStart);
            this.Controls.Add(this.textPageStart);
            this.Controls.Add(this.labelPageEnd);
            this.Controls.Add(this.textPageEnd);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.checkOutputSameFolder);
            this.Controls.Add(this.labelResultPath);
            this.Controls.Add(this.textResultPath);
            this.Controls.Add(this.buttonBrowseResult);
            this.Controls.Add(this.buttonSettings);
            this.Controls.Add(this.buttonStartCheck);
            this.Controls.Add(this.buttonClose);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // 設定フォルダーパス
        private System.Windows.Forms.Label labelSettingFolder;
        private System.Windows.Forms.TextBox textSettingFolder;
        private System.Windows.Forms.Button buttonChangeFolder;
        private System.Windows.Forms.Button buttonResetFolder;

        // チェックルール
        private System.Windows.Forms.Label labelCheckRule;
        private System.Windows.Forms.ComboBox comboCheckRule;

        // チェックパターン
        private System.Windows.Forms.Label labelCheckPattern;
        private System.Windows.Forms.ComboBox comboCheckPattern;
        private System.Windows.Forms.Button buttonSavePattern;

        // 分類
        private System.Windows.Forms.Label labelCategory;
        private System.Windows.Forms.ListBox listCategory;

        // 項目
        private System.Windows.Forms.Label labelItems;
        private System.Windows.Forms.ListView listViewItems;
        private System.Windows.Forms.ColumnHeader colItemName;
        private System.Windows.Forms.ColumnHeader colItemType;
        private System.Windows.Forms.ColumnHeader colItemNote;
        private System.Windows.Forms.ColumnHeader colItemLimit;

        // 項目ボタン
        private System.Windows.Forms.Label labelItemButtons;
        private System.Windows.Forms.Button buttonItemSelectAll;
        private System.Windows.Forms.Button buttonItemClearAll;

        // 指摘/注釈ボタン
        private System.Windows.Forms.Label labelNoteButtons;
        private System.Windows.Forms.Button buttonNoteSelectAll;
        private System.Windows.Forms.Button buttonNoteClearAll;

        // 対象
        private System.Windows.Forms.Label labelTarget;
        private System.Windows.Forms.RadioButton radioFolder;
        private System.Windows.Forms.Label labelFolderPath;
        private System.Windows.Forms.TextBox textFolderPath;
        private System.Windows.Forms.Button buttonBrowseFolder;
        private System.Windows.Forms.CheckBox checkSubFolder;
        private System.Windows.Forms.RadioButton radioFile;
        private System.Windows.Forms.Label labelFilePath;
        private System.Windows.Forms.TextBox textFilePath;
        private System.Windows.Forms.Button buttonBrowseFile;
        private System.Windows.Forms.RadioButton radioCurrentFile;
        private System.Windows.Forms.Label labelCurrentFilePath;
        private System.Windows.Forms.TextBox textCurrentFilePath;

        // ページ範囲
        private System.Windows.Forms.Label labelPageRange;
        private System.Windows.Forms.RadioButton radioAllPages;
        private System.Windows.Forms.RadioButton radioPageSpecify;
        private System.Windows.Forms.Label labelPageStart;
        private System.Windows.Forms.TextBox textPageStart;
        private System.Windows.Forms.Label labelPageEnd;
        private System.Windows.Forms.TextBox textPageEnd;

        // 結果
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.CheckBox checkOutputSameFolder;
        private System.Windows.Forms.Label labelResultPath;
        private System.Windows.Forms.TextBox textResultPath;
        private System.Windows.Forms.Button buttonBrowseResult;

        // 下部ボタン
        private System.Windows.Forms.Button buttonSettings;
        private System.Windows.Forms.Button buttonStartCheck;
        private System.Windows.Forms.Button buttonClose;
    }
}
