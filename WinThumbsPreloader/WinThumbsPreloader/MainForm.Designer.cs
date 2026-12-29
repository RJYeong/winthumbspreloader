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
            this.RegenerateCheckBox = new System.Windows.Forms.CheckBox();
            this.JobPanel = new System.Windows.Forms.TableLayoutPanel();
            this.JobNameLabel = new System.Windows.Forms.Label();
            this.JobNameTextBox = new System.Windows.Forms.TextBox();
            this.SaveJobButton = new System.Windows.Forms.Button();
            this.SavedJobsLabel = new System.Windows.Forms.Label();
            this.SavedJobsListView = new System.Windows.Forms.ListView();
            this.JobNameColumn = new System.Windows.Forms.ColumnHeader();
            this.JobFoldersColumn = new System.Windows.Forms.ColumnHeader();
            this.JobLastRunColumn = new System.Windows.Forms.ColumnHeader();
            this.JobButtonsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.LoadJobButton = new System.Windows.Forms.Button();
            this.DeleteJobButton = new System.Windows.Forms.Button();
            this.MoveJobUpButton = new System.Windows.Forms.Button();
            this.MoveJobDownButton = new System.Windows.Forms.Button();
            this.RunJobsButton = new System.Windows.Forms.Button();
            this.StatusLabel = new System.Windows.Forms.Label();
            this.AboutButton = new System.Windows.Forms.Button();
            this.StartButton = new System.Windows.Forms.Button();
            this.FolderButtonsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.MainPanel = new System.Windows.Forms.TableLayoutPanel();
            this.MainPanel.SuspendLayout();
            this.FolderButtonsPanel.SuspendLayout();
            this.JobPanel.SuspendLayout();
            this.JobButtonsPanel.SuspendLayout();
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
            this.MainPanel.Controls.Add(this.RegenerateCheckBox, 0, 4);
            this.MainPanel.Controls.Add(this.JobPanel, 0, 5);
            this.MainPanel.Controls.Add(this.SavedJobsLabel, 0, 6);
            this.MainPanel.Controls.Add(this.SavedJobsListView, 0, 7);
            this.MainPanel.Controls.Add(this.JobButtonsPanel, 1, 7);
            this.MainPanel.Controls.Add(this.StatusLabel, 0, 8);
            this.MainPanel.Controls.Add(this.AboutButton, 1, 8);
            this.MainPanel.SetColumnSpan(this.FoldersLabel, 2);
            this.MainPanel.SetColumnSpan(this.IncludeSubfoldersCheckBox, 2);
            this.MainPanel.SetColumnSpan(this.MultithreadedCheckBox, 2);
            this.MainPanel.SetColumnSpan(this.RegenerateCheckBox, 2);
            this.MainPanel.SetColumnSpan(this.JobPanel, 2);
            this.MainPanel.SetColumnSpan(this.SavedJobsLabel, 2);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Padding = new System.Windows.Forms.Padding(9);
            this.MainPanel.RowCount = 9;
            this.MainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.MainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.MainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.MainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.MainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.MainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.MainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.MainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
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
            // RegenerateCheckBox
            // 
            this.RegenerateCheckBox.AutoSize = true;
            this.RegenerateCheckBox.Name = "RegenerateCheckBox";
            this.RegenerateCheckBox.TabIndex = 5;
            this.RegenerateCheckBox.UseVisualStyleBackColor = true;
            // 
            // JobPanel
            // 
            this.JobPanel.AutoSize = true;
            this.JobPanel.ColumnCount = 4;
            this.JobPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.JobPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.JobPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.JobPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.JobPanel.Controls.Add(this.JobNameLabel, 0, 0);
            this.JobPanel.Controls.Add(this.JobNameTextBox, 1, 0);
            this.JobPanel.Controls.Add(this.SaveJobButton, 2, 0);
            this.JobPanel.Controls.Add(this.StartButton, 3, 0);
            this.JobPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.JobPanel.Margin = new System.Windows.Forms.Padding(0, 3, 0, 9);
            this.JobPanel.Name = "JobPanel";
            this.JobPanel.RowCount = 1;
            this.JobPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.JobPanel.TabIndex = 6;
            // 
            // JobNameLabel
            // 
            this.JobNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.JobNameLabel.AutoSize = true;
            this.JobNameLabel.Name = "JobNameLabel";
            this.JobNameLabel.TabIndex = 0;
            // 
            // JobNameTextBox
            // 
            this.JobNameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.JobNameTextBox.Name = "JobNameTextBox";
            this.JobNameTextBox.TabIndex = 1;
            this.JobNameTextBox.TextChanged += new System.EventHandler(this.JobNameTextBox_TextChanged);
            // 
            // SaveJobButton
            // 
            this.SaveJobButton.AutoSize = true;
            this.SaveJobButton.MinimumSize = new System.Drawing.Size(100, 25);
            this.SaveJobButton.Name = "SaveJobButton";
            this.SaveJobButton.TabIndex = 2;
            this.SaveJobButton.UseVisualStyleBackColor = true;
            this.SaveJobButton.Click += new System.EventHandler(this.SaveJobButton_Click);
            // 
            // StartButton
            // 
            this.StartButton.AutoSize = true;
            this.StartButton.MinimumSize = new System.Drawing.Size(100, 25);
            this.StartButton.Name = "StartButton";
            this.StartButton.TabIndex = 3;
            this.StartButton.UseVisualStyleBackColor = true;
            this.StartButton.Click += new System.EventHandler(this.StartButton_Click);
            // 
            // SavedJobsLabel
            // 
            this.SavedJobsLabel.AutoSize = true;
            this.SavedJobsLabel.Name = "SavedJobsLabel";
            this.SavedJobsLabel.TabIndex = 7;
            // 
            // SavedJobsListView
            // 
            this.SavedJobsListView.CheckBoxes = true;
            this.SavedJobsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.JobNameColumn, this.JobFoldersColumn, this.JobLastRunColumn });
            this.SavedJobsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SavedJobsListView.FullRowSelect = true;
            this.SavedJobsListView.HideSelection = false;
            this.SavedJobsListView.MultiSelect = false;
            this.SavedJobsListView.Name = "SavedJobsListView";
            this.SavedJobsListView.TabIndex = 8;
            this.SavedJobsListView.UseCompatibleStateImageBehavior = false;
            this.SavedJobsListView.View = System.Windows.Forms.View.Details;
            this.SavedJobsListView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.SavedJobsListView_ColumnClick);
            this.SavedJobsListView.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.SavedJobsListView_ItemChecked);
            this.SavedJobsListView.SelectedIndexChanged += new System.EventHandler(this.SavedJobsListView_SelectedIndexChanged);
            // 
            // JobNameColumn
            // 
            this.JobNameColumn.Width = 130;
            // 
            // JobFoldersColumn
            // 
            this.JobFoldersColumn.Width = 200;
            // 
            // JobLastRunColumn
            // 
            this.JobLastRunColumn.Width = 160;
            // 
            // JobButtonsPanel
            // 
            this.JobButtonsPanel.AutoSize = true;
            this.JobButtonsPanel.Controls.Add(this.LoadJobButton);
            this.JobButtonsPanel.Controls.Add(this.DeleteJobButton);
            this.JobButtonsPanel.Controls.Add(this.MoveJobUpButton);
            this.JobButtonsPanel.Controls.Add(this.MoveJobDownButton);
            this.JobButtonsPanel.Controls.Add(this.RunJobsButton);
            this.JobButtonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.JobButtonsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.JobButtonsPanel.Name = "JobButtonsPanel";
            this.JobButtonsPanel.TabIndex = 9;
            // 
            // LoadJobButton
            // 
            this.LoadJobButton.AutoSize = true;
            this.LoadJobButton.MinimumSize = new System.Drawing.Size(100, 25);
            this.LoadJobButton.Name = "LoadJobButton";
            this.LoadJobButton.TabIndex = 0;
            this.LoadJobButton.UseVisualStyleBackColor = true;
            this.LoadJobButton.Click += new System.EventHandler(this.LoadJobButton_Click);
            // 
            // DeleteJobButton
            // 
            this.DeleteJobButton.AutoSize = true;
            this.DeleteJobButton.MinimumSize = new System.Drawing.Size(100, 25);
            this.DeleteJobButton.Name = "DeleteJobButton";
            this.DeleteJobButton.TabIndex = 1;
            this.DeleteJobButton.UseVisualStyleBackColor = true;
            this.DeleteJobButton.Click += new System.EventHandler(this.DeleteJobButton_Click);
            // 
            // MoveJobUpButton
            // 
            this.MoveJobUpButton.AutoSize = true;
            this.MoveJobUpButton.MinimumSize = new System.Drawing.Size(100, 25);
            this.MoveJobUpButton.Name = "MoveJobUpButton";
            this.MoveJobUpButton.TabIndex = 2;
            this.MoveJobUpButton.UseVisualStyleBackColor = true;
            this.MoveJobUpButton.Click += new System.EventHandler(this.MoveJobUpButton_Click);
            // 
            // MoveJobDownButton
            // 
            this.MoveJobDownButton.AutoSize = true;
            this.MoveJobDownButton.MinimumSize = new System.Drawing.Size(100, 25);
            this.MoveJobDownButton.Name = "MoveJobDownButton";
            this.MoveJobDownButton.TabIndex = 3;
            this.MoveJobDownButton.UseVisualStyleBackColor = true;
            this.MoveJobDownButton.Click += new System.EventHandler(this.MoveJobDownButton_Click);
            // 
            // RunJobsButton
            // 
            this.RunJobsButton.AutoSize = true;
            this.RunJobsButton.MinimumSize = new System.Drawing.Size(100, 25);
            this.RunJobsButton.Name = "RunJobsButton";
            this.RunJobsButton.TabIndex = 4;
            this.RunJobsButton.UseVisualStyleBackColor = true;
            this.RunJobsButton.Click += new System.EventHandler(this.RunJobsButton_Click);
            // 
            // StatusLabel
            // 
            this.StatusLabel.AutoSize = true;
            this.StatusLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.StatusLabel.Name = "StatusLabel";
            this.StatusLabel.TabIndex = 10;
            // 
            // AboutButton
            // 
            this.AboutButton.AutoSize = true;
            this.AboutButton.MinimumSize = new System.Drawing.Size(100, 25);
            this.AboutButton.Name = "AboutButton";
            this.AboutButton.TabIndex = 11;
            this.AboutButton.UseVisualStyleBackColor = true;
            this.AboutButton.Click += new System.EventHandler(this.AboutButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 560);
            this.Controls.Add(this.MainPanel);
            this.MinimumSize = new System.Drawing.Size(520, 540);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WinThumbsPreloader";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.JobButtonsPanel.ResumeLayout(false);
            this.JobButtonsPanel.PerformLayout();
            this.JobPanel.ResumeLayout(false);
            this.JobPanel.PerformLayout();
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
        private System.Windows.Forms.CheckBox RegenerateCheckBox;
        private System.Windows.Forms.TableLayoutPanel JobPanel;
        private System.Windows.Forms.Label JobNameLabel;
        private System.Windows.Forms.TextBox JobNameTextBox;
        private System.Windows.Forms.Button SaveJobButton;
        private System.Windows.Forms.Label SavedJobsLabel;
        private System.Windows.Forms.ListView SavedJobsListView;
        private System.Windows.Forms.ColumnHeader JobNameColumn;
        private System.Windows.Forms.ColumnHeader JobFoldersColumn;
        private System.Windows.Forms.ColumnHeader JobLastRunColumn;
        private System.Windows.Forms.FlowLayoutPanel JobButtonsPanel;
        private System.Windows.Forms.Button LoadJobButton;
        private System.Windows.Forms.Button DeleteJobButton;
        private System.Windows.Forms.Button MoveJobUpButton;
        private System.Windows.Forms.Button MoveJobDownButton;
        private System.Windows.Forms.Button RunJobsButton;
        private System.Windows.Forms.Label StatusLabel;
        private System.Windows.Forms.Button AboutButton;
        private System.Windows.Forms.Button StartButton;
        private System.Windows.Forms.FlowLayoutPanel FolderButtonsPanel;
        private System.Windows.Forms.TableLayoutPanel MainPanel;
    }
}
