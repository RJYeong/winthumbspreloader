using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using WinThumbsPreloader.Properties;

namespace WinThumbsPreloader
{
    //Shown when the application starts without arguments. Lets the user choose folders and start the preloader.
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            Font = SystemFonts.MessageBoxFont;
            Icon = Resources.MainIcon;
            FoldersLabel.Text = Resources.MainForm_Folders;
            AddFolderButton.Text = Resources.MainForm_AddFolder;
            RemoveFolderButton.Text = Resources.MainForm_RemoveFolder;
            IncludeSubfoldersCheckBox.Text = Resources.MainForm_IncludeSubfolders;
            MultithreadedCheckBox.Text = Resources.MainForm_Multithreaded;
            AboutButton.Text = Resources.MainForm_About;
            StartButton.Text = Resources.MainForm_Start;
            UpdateButtons();
        }

        private void AddFolderButton_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                folderBrowserDialog.Description = Resources.MainForm_ChooseFolder;
                folderBrowserDialog.ShowNewFolderButton = false;
                //Open at the last added folder, because folders to preload are often next to each other
                if (FoldersListBox.Items.Count > 0) folderBrowserDialog.SelectedPath = (string)FoldersListBox.Items[FoldersListBox.Items.Count - 1];
                if (folderBrowserDialog.ShowDialog(this) == DialogResult.OK) AddFolder(folderBrowserDialog.SelectedPath);
            }
        }

        private void AddFolder(string folderPath)
        {
            //Virtual folders, such as This PC, have no path
            if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath)) return;

            string fullFolderPath = Path.GetFullPath(folderPath);
            //A drive needs its trailing separator: "C:" is the current folder of the drive, and not its root
            if (fullFolderPath != Path.GetPathRoot(fullFolderPath)) fullFolderPath = fullFolderPath.TrimEnd(Path.DirectorySeparatorChar);

            if (!FoldersListBox.Items.Cast<string>().Contains(fullFolderPath, StringComparer.OrdinalIgnoreCase)) FoldersListBox.Items.Add(fullFolderPath);
            UpdateButtons();
        }

        private void RemoveFolderButton_Click(object sender, EventArgs e)
        {
            RemoveSelectedFolders();
        }

        private void FoldersListBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete) RemoveSelectedFolders();
        }

        private void RemoveSelectedFolders()
        {
            foreach (string selectedFolderPath in FoldersListBox.SelectedItems.Cast<string>().ToList())
            {
                FoldersListBox.Items.Remove(selectedFolderPath);
            }
            UpdateButtons();
        }

        private void FoldersListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void FoldersListBox_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void FoldersListBox_DragDrop(object sender, DragEventArgs e)
        {
            foreach (string droppedPath in (string[])e.Data.GetData(DataFormats.FileDrop))
            {
                AddFolder(droppedPath); //Ignores files
            }
        }

        private void UpdateButtons()
        {
            RemoveFolderButton.Enabled = FoldersListBox.SelectedItems.Count > 0;
            StartButton.Enabled = FoldersListBox.Items.Count > 0;
        }

        private void AboutButton_Click(object sender, EventArgs e)
        {
            using (AboutForm aboutForm = new AboutForm()) aboutForm.ShowDialog(this);
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            List<string> folderPaths = FoldersListBox.Items.Cast<string>().ToList();
            List<string> missingFolderPaths = folderPaths.Where(folderPath => !Directory.Exists(folderPath)).ToList();
            if (missingFolderPaths.Count > 0)
            {
                ShowError(Resources.MainForm_FoldersNotFound + Environment.NewLine + string.Join(Environment.NewLine, missingFolderPaths));
                return;
            }

            StatusLabel.Text = "";
            //While the window is hidden, the progress dialog has no owner window, as in a command line run.
            //ProgressDialog.Show blocks this thread until the dialog exists, so this thread must not own the dialog's parent.
            Hide();
            try
            {
                new ThumbnailsPreloader(folderPaths, IncludeSubfoldersCheckBox.Checked, MultithreadedCheckBox.Checked, ShowResult);
            }
            catch (Exception exception)
            {
                Show();
                ShowError(exception.Message);
            }
        }

        private void ShowResult(ThumbnailsPreloader finishedPreloader)
        {
            if (finishedPreloader.state != ThumbnailsPreloaderState.Done)
            {
                StatusLabel.Text = string.Format(Resources.MainForm_Stopped, finishedPreloader.processedItemsCount, finishedPreloader.totalItemsCount);
            }
            else if (finishedPreloader.totalItemsCount == 0)
            {
                StatusLabel.Text = Resources.MainForm_NoFilesFound;
            }
            else
            {
                StatusLabel.Text = string.Format(Resources.MainForm_Finished, finishedPreloader.processedItemsCount);
            }
            Show();
            Activate();
        }

        private void ShowError(string errorMessage)
        {
            MessageBox.Show(this, errorMessage, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
