namespace WinThumbsPreloader
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.FoldersLabel = new System.Windows.Forms.Label();
            this.FoldersListBox = new System.Windows.Forms.ListBox();
            this.AddFolderButton = new System.Windows.Forms.Button();
            this.RemoveFolderButton = new System.Windows.Forms.Button();
            this.IncludeSubfoldersCheckBox = new System.Windows.Forms.CheckBox();
            this.MultithreadedCheckBox = new System.Windows.Forms.CheckBox();
            this.StatusLabel = new System.Windows.Forms.Label();
            this.AboutButton = new System.Windows.Forms.Button();
            this.StartButton = new System.Windows.Forms.Button();
            this.FolderButtonsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.BottomButtonsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.MainPanel = new System.Windows.Forms.TableLayoutPanel();
            this.MainPanel.SuspendLayout();
            this.FolderButtonsPanel.SuspendLayout();
            this.BottomButtonsPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // MainPanel
            // 
            this.MainPanel.ColumnCount = 2;
            this.MainPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.MainPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.MainPanel.Controls.Add(this.FoldersLabel, 0, 0);
            this.MainPanel.Controls.Add(this.FoldersListBox, 0, 1);
            this.MainPanel.Controls.Add(this.FolderButtonsPanel, 1, 1);
            this.MainPanel.Controls.Add(this.IncludeSubfoldersCheckBox, 0, 2);
            this.MainPanel.Controls.Add(this.MultithreadedCheckBox, 0, 3);
            this.MainPanel.Controls.Add(this.StatusLabel, 0, 4);
            this.MainPanel.Controls.Add(this.BottomButtonsPanel, 0, 5);
            this.MainPanel.SetColumnSpan(this.FoldersLabel, 2);
            this.MainPanel.SetColumnSpan(this.IncludeSubfoldersCheckBox, 2);
            this.MainPanel.SetColumnSpan(this.MultithreadedCheckBox, 2);
            this.MainPanel.SetColumnSpan(this.StatusLabel, 2);
            this.MainPanel.SetColumnSpan(this.BottomButtonsPanel, 2);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Padding = new System.Windows.Forms.Padding(9);
            this.MainPanel.RowCount = 6;
            this.MainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.MainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.MainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.MainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.MainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.MainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // FoldersLabel
            // 
            this.FoldersLabel.AutoSize = true;
            this.FoldersLabel.Name = "FoldersLabel";
            this.FoldersLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.FoldersLabel.TabIndex = 0;
            // 
            // FoldersListBox
            // 
            this.FoldersListBox.AllowDrop = true;
            this.FoldersListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FoldersListBox.HorizontalScrollbar = true;
            this.FoldersListBox.IntegralHeight = false;
            this.FoldersListBox.Name = "FoldersListBox";
            this.FoldersListBox.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.FoldersListBox.TabIndex = 1;
            this.FoldersListBox.SelectedIndexChanged += new System.EventHandler(this.FoldersListBox_SelectedIndexChanged);
            this.FoldersListBox.DragDrop += new System.Windows.Forms.DragEventHandler(this.FoldersListBox_DragDrop);
            this.FoldersListBox.DragEnter += new System.Windows.Forms.DragEventHandler(this.FoldersListBox_DragEnter);
            this.FoldersListBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FoldersListBox_KeyDown);
            // 
            // FolderButtonsPanel
            // 
            this.FolderButtonsPanel.AutoSize = true;
            this.FolderButtonsPanel.Controls.Add(this.AddFolderButton);
            this.FolderButtonsPanel.Controls.Add(this.RemoveFolderButton);
            this.FolderButtonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.FolderButtonsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.FolderButtonsPanel.Name = "FolderButtonsPanel";
            this.FolderButtonsPanel.TabIndex = 2;
            // 
            // AddFolderButton
            // 
            this.AddFolderButton.AutoSize = true;
            this.AddFolderButton.MinimumSize = new System.Drawing.Size(100, 25);
            this.AddFolderButton.Name = "AddFolderButton";
            this.AddFolderButton.TabIndex = 0;
            this.AddFolderButton.UseVisualStyleBackColor = true;
            this.AddFolderButton.Click += new System.EventHandler(this.AddFolderButton_Click);
            // 
            // RemoveFolderButton
            // 
            this.RemoveFolderButton.AutoSize = true;
            this.RemoveFolderButton.MinimumSize = new System.Drawing.Size(100, 25);
            this.RemoveFolderButton.Name = "RemoveFolderButton";
            this.RemoveFolderButton.TabIndex = 1;
            this.RemoveFolderButton.UseVisualStyleBackColor = true;
            this.RemoveFolderButton.Click += new System.EventHandler(this.RemoveFolderButton_Click);
            // 
            // IncludeSubfoldersCheckBox
            // 
            this.IncludeSubfoldersCheckBox.AutoSize = true;
            this.IncludeSubfoldersCheckBox.Checked = true;
            this.IncludeSubfoldersCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.IncludeSubfoldersCheckBox.Name = "IncludeSubfoldersCheckBox";
            this.IncludeSubfoldersCheckBox.TabIndex = 3;
            this.IncludeSubfoldersCheckBox.UseVisualStyleBackColor = true;
            // 
            // MultithreadedCheckBox
            // 
            this.MultithreadedCheckBox.AutoSize = true;
            this.MultithreadedCheckBox.Checked = true;
            this.MultithreadedCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.MultithreadedCheckBox.Name = "MultithreadedCheckBox";
            this.MultithreadedCheckBox.TabIndex = 4;
            this.MultithreadedCheckBox.UseVisualStyleBackColor = true;
            // 
            // StatusLabel
            // 
            this.StatusLabel.AutoSize = true;
            this.StatusLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.StatusLabel.Name = "StatusLabel";
            this.StatusLabel.TabIndex = 5;
            // 
            // BottomButtonsPanel
            // 
            this.BottomButtonsPanel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.BottomButtonsPanel.AutoSize = true;
            this.BottomButtonsPanel.Controls.Add(this.AboutButton);
            this.BottomButtonsPanel.Controls.Add(this.StartButton);
            this.BottomButtonsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.BottomButtonsPanel.Name = "BottomButtonsPanel";
            this.BottomButtonsPanel.TabIndex = 6;
            this.BottomButtonsPanel.WrapContents = false;
            // 
            // AboutButton
            // 
            this.AboutButton.AutoSize = true;
            this.AboutButton.MinimumSize = new System.Drawing.Size(100, 25);
            this.AboutButton.Name = "AboutButton";
            this.AboutButton.TabIndex = 0;
            this.AboutButton.UseVisualStyleBackColor = true;
            this.AboutButton.Click += new System.EventHandler(this.AboutButton_Click);
            // 
            // StartButton
            // 
            this.StartButton.AutoSize = true;
            this.StartButton.MinimumSize = new System.Drawing.Size(100, 25);
            this.StartButton.Name = "StartButton";
            this.StartButton.TabIndex = 1;
            this.StartButton.UseVisualStyleBackColor = true;
            this.StartButton.Click += new System.EventHandler(this.StartButton_Click);
            // 
            // MainForm
            // 
            this.AcceptButton = this.StartButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 330);
            this.Controls.Add(this.MainPanel);
            this.MinimumSize = new System.Drawing.Size(400, 300);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WinThumbsPreloader";
            this.BottomButtonsPanel.ResumeLayout(false);
            this.BottomButtonsPanel.PerformLayout();
            this.FolderButtonsPanel.ResumeLayout(false);
            this.FolderButtonsPanel.PerformLayout();
            this.MainPanel.ResumeLayout(false);
            this.MainPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label FoldersLabel;
        private System.Windows.Forms.ListBox FoldersListBox;
        private System.Windows.Forms.Button AddFolderButton;
        private System.Windows.Forms.Button RemoveFolderButton;
        private System.Windows.Forms.CheckBox IncludeSubfoldersCheckBox;
        private System.Windows.Forms.CheckBox MultithreadedCheckBox;
        private System.Windows.Forms.Label StatusLabel;
        private System.Windows.Forms.Button AboutButton;
        private System.Windows.Forms.Button StartButton;
        private System.Windows.Forms.FlowLayoutPanel FolderButtonsPanel;
        private System.Windows.Forms.FlowLayoutPanel BottomButtonsPanel;
        private System.Windows.Forms.TableLayoutPanel MainPanel;
    }
}
