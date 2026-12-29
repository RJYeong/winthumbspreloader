using System;
using System.Windows.Forms;
using System.IO;
using WinThumbsPreloader.Properties;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace WinThumbsPreloader
{
    public enum ThumbnailsPreloaderState
    {
        New,
        GettingNumberOfItems,
        Processing,
        Canceled,
        Done
    }

    //Preload all thumbnails, show progress dialog
    class ThumbnailsPreloader
    {
        private readonly List<DirectoryScanner> directoryScanners;
        private readonly Action<ThumbnailsPreloader> completed; //Null when the application must exit after processing
        private readonly string progressTitlePrefix = "";
        private readonly bool forceExtraction;
        private ProgressDialog progressDialog;
        private System.Windows.Forms.Timer progressDialogUpdateTimer;

        protected bool _multiThreaded;

        private static readonly TimeSpan throughputMeasurementInterval = TimeSpan.FromSeconds(2);
        private static readonly TimeSpan cancellationCheckInterval = TimeSpan.FromMilliseconds(100);
        private const int MinimumFilesPerMeasurement = 32; //With fewer files, the measured throughput is mostly noise

        public volatile ThumbnailsPreloaderState state = ThumbnailsPreloaderState.GettingNumberOfItems;
        public ThumbnailsPreloaderState prevState = ThumbnailsPreloaderState.New;
        public int totalItemsCount = 0;
        public int processedItemsCount = 0;
        public bool isCanceledByUser; //Set before completed is called
        public volatile string currentFile = "";

        string executablePath = "";

        public ThumbnailsPreloader(string path, bool includeNestedDirectories, bool silentMode, bool multiThreaded)
        {
            //Set the process priority to Below Normal to prevent system unresponsiveness
            using (Process p = Process.GetCurrentProcess())
                p.PriorityClass = ProcessPriorityClass.BelowNormal;

            // Single File Mode for when passing a file through the command line or preloading a .svg file
            executablePath = Process.GetCurrentProcess().MainModule.FileName;
            FileAttributes fAt = File.GetAttributes(path);
            if (!fAt.HasFlag(FileAttributes.Directory)) // path is file and not a directory, so the application had to be run in single file mode:
            {
                ThumbnailPreloader.PreloadThumbnail(path); // generating thumbnail
                Environment.Exit(0); //  done, let's exit this app instance
            }

            // Normal mode for when passing a directory through the command line
            directoryScanners = new List<DirectoryScanner> { new DirectoryScanner(path, includeNestedDirectories) };
            if (!silentMode)
            {
                InitProgressDialog();
                InitProgressDialogUpdateTimer();
            }
            _multiThreaded = multiThreaded;
            Run();
        }

        //Preloads the directories of a job in one run and shows one progress dialog. Must be called on a thread with a message loop.
        //Calls completed on that thread, after processing or cancellation, instead of exiting the application.
        public ThumbnailsPreloader(PreloadJob preloadJob, IEnumerable<string> directoryPaths, string progressTitlePrefix, Action<ThumbnailsPreloader> completed)
        {
            directoryScanners = directoryPaths.Select(directoryPath => new DirectoryScanner(directoryPath, preloadJob.IncludeSubfolders)).ToList();
            this.completed = completed;
            this.progressTitlePrefix = progressTitlePrefix;
            _multiThreaded = preloadJob.UseMultipleThreads;
            forceExtraction = preloadJob.RegenerateExisting;
            InitProgressDialog();
            InitProgressDialogUpdateTimer();
            Run();
        }

        private void InitProgressDialog()
        {
            progressDialog = new ProgressDialog();
            progressDialog.AutoClose = false;
            progressDialog.ShowTimeRemaining = false;
            progressDialog.Title = progressTitlePrefix + "WinThumbsPreloader";
            progressDialog.CancelMessage = Resources.ThumbnailsPreloader_CancelMessage;
            progressDialog.Maximum = 100;
            progressDialog.Value = 0;
            progressDialog.Show();
            UpdateProgressDialog(null, null);
        }

        private void InitProgressDialogUpdateTimer()
        {
            progressDialogUpdateTimer = new System.Windows.Forms.Timer();
            progressDialogUpdateTimer.Interval = 250;
            progressDialogUpdateTimer.Tick += new EventHandler(UpdateProgressDialog);
            progressDialogUpdateTimer.Start();
        }

        private void UpdateProgressDialog(object sender, EventArgs e)
        {
            if (progressDialog.HasUserCancelled)
            {
                state = ThumbnailsPreloaderState.Canceled;
            }
            else if (state == ThumbnailsPreloaderState.GettingNumberOfItems)
            {
                if (prevState != state)
                {
                    prevState = state;
                    progressDialog.Line1 = Resources.ThumbnailsPreloader_PreloadingThumbnails;
                    progressDialog.Line3 = Resources.ThumbnailsPreloader_CalculatingNumberOfItems;
                    progressDialog.Marquee = true;
                }
                progressDialog.Line2 = String.Format(Resources.ThumbnailsPreloader_Discovered0Items, totalItemsCount);
            }
            else if (state == ThumbnailsPreloaderState.Processing)
            {
                if (prevState != state)
                {
                    prevState = state;
                    progressDialog.Line1 = String.Format(Resources.ThumbnailsPreloader_PreloadingThumbnailsFor0Items, totalItemsCount);
                    progressDialog.Maximum = totalItemsCount;
                    progressDialog.Marquee = false;
                }
                int currentProcessedItemsCount = Volatile.Read(ref processedItemsCount);
                progressDialog.Title = progressTitlePrefix + String.Format(Resources.ThumbnailsPreloader_Processing, (currentProcessedItemsCount * 100) / totalItemsCount);
                progressDialog.Line2 = Resources.ThumbnailsPreloader_Name + ": " + Path.GetFileName(currentFile);
                progressDialog.Line3 = String.Format(Resources.ThumbnailsPreloader_ItemsRemaining, totalItemsCount - currentProcessedItemsCount);
                progressDialog.Value = currentProcessedItemsCount;
            }
        }

        private async void Run()
        {
            try
            {
                await Task.Run(() => ProcessDirectories());
            }
            finally
            {
                if (completed != null)
                {
                    isCanceledByUser = progressDialog.HasUserCancelled;
                    progressDialogUpdateTimer.Dispose();
                    progressDialog.Dispose();
                    completed(this);
                }
            }
            if (completed == null) Application.Exit();
        }

        private void ProcessDirectories()
        {
            //Set the process priority to Below Normal to prevent system unresponsiveness
            using (Process p = Process.GetCurrentProcess())
                p.PriorityClass = ProcessPriorityClass.BelowNormal;

            state = ThumbnailsPreloaderState.GettingNumberOfItems;

            List<string> items = new List<string>();
            foreach (DirectoryScanner directoryScanner in directoryScanners)
            {
                List<string> directoryItems = new List<string>();
                foreach (Tuple<int, List<string>> itemsCount in directoryScanner.GetItemsCount()) //Get items and items count
                {
                    totalItemsCount = items.Count + itemsCount.Item1;
                    directoryItems = itemsCount.Item2;
                    if (state == ThumbnailsPreloaderState.Canceled) return;
                }
                items.AddRange(directoryItems);
            }
            if (directoryScanners.Count > 1)
            {
                //A selected directory can be inside another selected directory
                items = items.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                totalItemsCount = items.Count;
            }
            if (totalItemsCount == 0)
            {
                state = ThumbnailsPreloaderState.Done;
                return;
            }

            state = ThumbnailsPreloaderState.Processing; //Start processing
            if (!_multiThreaded)
            {
                foreach (string item in items)
                {
                    try
                    {
                        currentFile = item;
                        ThumbnailPreloader.PreloadThumbnail(item, forceExtraction);
                        if (Interlocked.Increment(ref processedItemsCount) == totalItemsCount) state = ThumbnailsPreloaderState.Done;
                        if (state == ThumbnailsPreloaderState.Canceled) return;
                    }
                    catch (Exception) { } // Do nothing
                }
            }
            else
            {
                ProcessWithAdaptiveWorkers(items);
            }
        }

        private void ProcessWithAdaptiveWorkers(List<string> items)
        {
            AdaptiveWorkerController workerController = new AdaptiveWorkerController();
            ThumbnailWorkerPool workerPool = new ThumbnailWorkerPool(
                items,
                () => new ThumbnailPreloader(forceExtraction),
                filePath => currentFile = filePath,
                isSuccessful => Interlocked.Increment(ref processedItemsCount));

            Stopwatch measurementStopwatch = Stopwatch.StartNew();
            int processedItemsCountAtMeasurementStart = 0;
            workerPool.SetWorkerCount(workerController.WorkerCount);

            while (!workerPool.WaitForCompletion(cancellationCheckInterval))
            {
                if (state == ThumbnailsPreloaderState.Canceled)
                {
                    workerPool.Cancel();
                    return; //The worker threads are background threads, so the application does not wait for files in progress
                }

                TimeSpan measurementDuration = measurementStopwatch.Elapsed;
                int currentProcessedItemsCount = Volatile.Read(ref processedItemsCount);
                int measuredItemsCount = currentProcessedItemsCount - processedItemsCountAtMeasurementStart;
                if (measurementDuration < throughputMeasurementInterval || measuredItemsCount < MinimumFilesPerMeasurement) continue;

                workerPool.SetWorkerCount(workerController.RecordThroughput(measuredItemsCount / measurementDuration.TotalSeconds));
                processedItemsCountAtMeasurementStart = currentProcessedItemsCount;
                measurementStopwatch.Restart();
            }
            state = ThumbnailsPreloaderState.Done;
        }
    }
}
