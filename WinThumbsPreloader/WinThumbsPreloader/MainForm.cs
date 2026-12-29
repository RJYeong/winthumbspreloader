using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using WinThumbsPreloader.Properties;

namespace WinThumbsPreloader
{
    //Shown when the application starts without arguments. Lets the user choose folders, save them as jobs, and run the jobs.
    public partial class MainForm : Form
    {
        private readonly PreloadJobStore jobStore;
        private List<PreloadJob> savedJobs = new List<PreloadJob>();
        private int sortedColumnIndex = -1; //-1 when the jobs are in an order that the user made
        private bool isSortedDescending;

        public MainForm() : this(PreloadJobStore.DefaultFilePath)
        {
        }

        public MainForm(string jobsFilePath)
        {
            InitializeComponent();
            Font = SystemFonts.MessageBoxFont;
            Icon = Resources.MainIcon;
            FoldersLabel.Text = Resources.MainForm_Folders;
            AddFolderButton.Text = Resources.MainForm_AddFolder;
            RemoveFolderButton.Text = Resources.MainForm_RemoveFolder;
            IncludeSubfoldersCheckBox.Text = Resources.MainForm_IncludeSubfolders;
            MultithreadedCheckBox.Text = Resources.MainForm_Multithreaded;
            RegenerateCheckBox.Text = Resources.MainForm_Regenerate;
            JobNameLabel.Text = Resources.MainForm_JobName;
            SaveJobButton.Text = Resources.MainForm_SaveJob;
            StartButton.Text = Resources.MainForm_Start;
            SavedJobsLabel.Text = Resources.MainForm_SavedJobs;
            JobNameColumn.Text = Resources.MainForm_NameColumn;
            JobFoldersColumn.Text = Resources.MainForm_FoldersColumn;
            JobLastRunColumn.Text = Resources.MainForm_LastRunColumn;
            LoadJobButton.Text = Resources.MainForm_LoadJob;
            DeleteJobButton.Text = Resources.MainForm_DeleteJob;
            MoveJobUpButton.Text = Resources.MainForm_MoveUp;
            MoveJobDownButton.Text = Resources.MainForm_MoveDown;
            RunJobsButton.Text = Resources.MainForm_RunJobs;
            AboutButton.Text = Resources.MainForm_About;
            jobStore = new PreloadJobStore(jobsFilePath);
            UpdateButtons();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                savedJobs = jobStore.Load();
            }
            catch (Exception exception)
            {
                ShowWarning(Resources.MainForm_LoadFailed + Environment.NewLine + exception.Message);
            }
            ShowSavedJobs(null);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ReadCheckedJobs()) StoreSavedJobs();
        }

        #region Folder selection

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

        private void StartButton_Click(object sender, EventArgs e)
        {
            RunJobs(new List<PreloadJob> { CreateJobFromSelection() });
        }

        private PreloadJob CreateJobFromSelection()
        {
            return new PreloadJob
            {
                Name = JobNameTextBox.Text.Trim(),
                FolderPaths = FoldersListBox.Items.Cast<string>().ToList(),
                IncludeSubfolders = IncludeSubfoldersCheckBox.Checked,
                UseMultipleThreads = MultithreadedCheckBox.Checked,
                RegenerateExisting = RegenerateCheckBox.Checked
            };
        }

        #endregion

        #region Saved jobs

        private PreloadJob SelectedJob
        {
            get { return SavedJobsListView.SelectedItems.Count > 0 ? (PreloadJob)SavedJobsListView.SelectedItems[0].Tag : null; }
        }

        private void JobNameTextBox_TextChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void SaveJobButton_Click(object sender, EventArgs e)
        {
            PreloadJob newJob = CreateJobFromSelection();
            if (FindSavedJobIndex(newJob.Name) >= 0 && !Confirm(string.Format(Resources.MainForm_ConfirmReplace, newJob.Name))) return;
            SaveJob(newJob);
        }

        private int FindSavedJobIndex(string jobName)
        {
            return savedJobs.FindIndex(savedJob => string.Equals(savedJob.Name, jobName, StringComparison.CurrentCultureIgnoreCase));
        }

        //Replaces the saved job with the same name, and keeps its place in the list
        private void SaveJob(PreloadJob newJob)
        {
            ReadCheckedJobs();
            int savedJobIndex = FindSavedJobIndex(newJob.Name);
            if (savedJobIndex >= 0)
            {
                newJob.IsQueued = savedJobs[savedJobIndex].IsQueued;
                newJob.LastRun = savedJobs[savedJobIndex].LastRun;
                savedJobs[savedJobIndex] = newJob;
            }
            else
            {
                newJob.IsQueued = true;
                savedJobs.Add(newJob);
            }
            StoreSavedJobs();
            ShowSavedJobs(newJob);
        }

        private void LoadJobButton_Click(object sender, EventArgs e)
        {
            PreloadJob jobToLoad = SelectedJob;
            JobNameTextBox.Text = jobToLoad.Name;
            FoldersListBox.Items.Clear();
            //Missing folders are also listed, because their drive can be disconnected for now
            foreach (string folderPath in jobToLoad.FolderPaths) FoldersListBox.Items.Add(folderPath);
            IncludeSubfoldersCheckBox.Checked = jobToLoad.IncludeSubfolders;
            MultithreadedCheckBox.Checked = jobToLoad.UseMultipleThreads;
            RegenerateCheckBox.Checked = jobToLoad.RegenerateExisting;
            UpdateButtons();
        }

        private void DeleteJobButton_Click(object sender, EventArgs e)
        {
            if (Confirm(string.Format(Resources.MainForm_ConfirmDelete, SelectedJob.Name))) DeleteJob(SelectedJob);
        }

        private void DeleteJob(PreloadJob jobToDelete)
        {
            ReadCheckedJobs();
            savedJobs.Remove(jobToDelete);
            StoreSavedJobs();
            ShowSavedJobs(null);
        }

        private void MoveJobUpButton_Click(object sender, EventArgs e)
        {
            MoveSelectedJob(-1);
        }

        private void MoveJobDownButton_Click(object sender, EventArgs e)
        {
            MoveSelectedJob(1);
        }

        private void MoveSelectedJob(int positionChange)
        {
            ReadCheckedJobs();
            PreloadJob jobToMove = SelectedJob;
            int newJobIndex = savedJobs.IndexOf(jobToMove) + positionChange;
            savedJobs.Remove(jobToMove);
            savedJobs.Insert(newJobIndex, jobToMove);
            sortedColumnIndex = -1;
            StoreSavedJobs();
            ShowSavedJobs(jobToMove);
        }

        //Sorts by the clicked column. A second click on the same column reverses the order.
        private void SavedJobsListView_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            ReadCheckedJobs();
            PreloadJob selectedJob = SelectedJob;
            isSortedDescending = e.Column == sortedColumnIndex && !isSortedDescending;
            sortedColumnIndex = e.Column;

            IEnumerable<PreloadJob> sortedJobs;
            if (e.Column == JobLastRunColumn.Index) sortedJobs = savedJobs.OrderBy(savedJob => savedJob.LastRun);
            else if (e.Column == JobFoldersColumn.Index) sortedJobs = savedJobs.OrderBy(savedJob => FormatFolders(savedJob), StringComparer.CurrentCultureIgnoreCase);
            else sortedJobs = savedJobs.OrderBy(savedJob => savedJob.Name, StringComparer.CurrentCultureIgnoreCase);
            savedJobs = (isSortedDescending ? sortedJobs.Reverse() : sortedJobs).ToList();

            StoreSavedJobs();
            ShowSavedJobs(selectedJob);
        }

        private void SavedJobsListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void SavedJobsListView_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            UpdateButtons();
        }

        private void RunJobsButton_Click(object sender, EventArgs e)
        {
            ReadCheckedJobs();
            RunJobs(savedJobs.Where(savedJob => savedJob.IsQueued).ToList());
        }

        //Copies the check boxes to the jobs. Returns true when a check box was changed.
        //The jobs are not updated in ItemChecked, because Windows also raises that event while it fills the list.
        private bool ReadCheckedJobs()
        {
            bool isChanged = false;
            foreach (ListViewItem jobListItem in SavedJobsListView.Items)
            {
                PreloadJob listedJob = (PreloadJob)jobListItem.Tag;
                isChanged |= listedJob.IsQueued != jobListItem.Checked;
                listedJob.IsQueued = jobListItem.Checked;
            }
            return isChanged;
        }

        private void ShowSavedJobs(PreloadJob jobToSelect)
        {
            SavedJobsListView.BeginUpdate();
            SavedJobsListView.Items.Clear();
            foreach (PreloadJob savedJob in savedJobs)
            {
                string lastRunText = savedJob.LastRun.HasValue ? savedJob.LastRun.Value.ToString("g") : "";
                ListViewItem jobListItem = new ListViewItem(new[] { savedJob.Name, FormatFolders(savedJob), lastRunText });
                jobListItem.Tag = savedJob;
                jobListItem.Checked = savedJob.IsQueued;
                SavedJobsListView.Items.Add(jobListItem);
                if (savedJob == jobToSelect)
                {
                    jobListItem.Selected = true;
                    jobListItem.EnsureVisible();
                }
            }
            SavedJobsListView.EndUpdate();
            UpdateButtons();
        }

        private static string FormatFolders(PreloadJob preloadJob)
        {
            return string.Join("; ", preloadJob.FolderPaths);
        }

        private void StoreSavedJobs()
        {
            try
            {
                jobStore.Save(savedJobs);
            }
            catch (Exception exception)
            {
                ShowWarning(Resources.MainForm_SaveFailed + Environment.NewLine + exception.Message);
            }
        }

        #endregion

        private void RunJobs(List<PreloadJob> jobsToRun)
        {
            StatusLabel.Text = "";
            //While the window is hidden, the progress dialog has no owner window, as in a command line run.
            //ProgressDialog.Show blocks this thread until the dialog exists, so this thread must not own the dialog's parent.
            Hide();
            new PreloadJobQueue(jobsToRun, finishedJob => finishedJob.LastRun = DateTime.Now, ShowResult).Start();
        }

        private void ShowResult(PreloadJobQueue finishedQueue)
        {
            string resultText;
            if (finishedQueue.JobsCount > 1)
            {
                resultText = string.Format(
                    finishedQueue.IsStopped ? Resources.MainForm_QueueStopped : Resources.MainForm_QueueFinished,
                    finishedQueue.FinishedJobsCount, finishedQueue.JobsCount, finishedQueue.ProcessedFilesCount);
            }
            else if (finishedQueue.IsStopped)
            {
                resultText = string.Format(Resources.MainForm_Stopped, finishedQueue.ProcessedFilesCount, finishedQueue.FoundFilesCount);
            }
            else if (finishedQueue.FoundFilesCount == 0)
            {
                resultText = Resources.MainForm_NoFilesFound;
            }
            else
            {
                resultText = string.Format(Resources.MainForm_Finished, finishedQueue.ProcessedFilesCount);
            }

            StatusLabel.Text = resultText;
            Show();
            Activate();
            if (finishedQueue.JobsCount > 0 && savedJobs.Count > 0)
            {
                ReadCheckedJobs();
                StoreSavedJobs();
                ShowSavedJobs(SelectedJob); //Shows the new times of the last run
            }
            if (finishedQueue.Error != null) ShowWarning(finishedQueue.Error.Message);
            if (finishedQueue.MissingFolderPaths.Count > 0)
            {
                ShowWarning(Resources.MainForm_FoldersNotFound + Environment.NewLine + string.Join(Environment.NewLine, finishedQueue.MissingFolderPaths.Distinct()));
            }
        }

        private void UpdateButtons()
        {
            bool hasFolders = FoldersListBox.Items.Count > 0;
            RemoveFolderButton.Enabled = FoldersListBox.SelectedItems.Count > 0;
            StartButton.Enabled = hasFolders;
            SaveJobButton.Enabled = hasFolders && JobNameTextBox.Text.Trim().Length > 0;

            int selectedJobIndex = SelectedJob == null ? -1 : savedJobs.IndexOf(SelectedJob);
            LoadJobButton.Enabled = selectedJobIndex >= 0;
            DeleteJobButton.Enabled = selectedJobIndex >= 0;
            MoveJobUpButton.Enabled = selectedJobIndex > 0;
            MoveJobDownButton.Enabled = selectedJobIndex >= 0 && selectedJobIndex < savedJobs.Count - 1;
            RunJobsButton.Enabled = SavedJobsListView.Items.Cast<ListViewItem>().Any(jobListItem => jobListItem.Checked);
        }

        private void AboutButton_Click(object sender, EventArgs e)
        {
            using (AboutForm aboutForm = new AboutForm()) aboutForm.ShowDialog(this);
        }

        private bool Confirm(string questionText)
        {
            return MessageBox.Show(this, questionText, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void ShowWarning(string warningText)
        {
            MessageBox.Show(this, warningText, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
