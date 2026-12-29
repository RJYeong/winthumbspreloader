using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WinThumbsPreloader
{
    //Runs jobs one after another. Stops at the first job that is canceled or fails.
    class PreloadJobQueue
    {
        private readonly List<PreloadJob> preloadJobs;
        private readonly Action<PreloadJob> jobFinished;
        private readonly Action<PreloadJobQueue> completed;
        private int currentJobIndex = -1;

        public readonly List<string> MissingFolderPaths = new List<string>();
        public int FinishedJobsCount { get; private set; }
        public int ProcessedFilesCount { get; private set; }
        public int FoundFilesCount { get; private set; }
        public bool IsStopped { get; private set; }
        public Exception Error { get; private set; }
        public int JobsCount { get { return preloadJobs.Count; } }

        //Both actions are called on the thread that calls Start. completed is called once, at the end.
        public PreloadJobQueue(IEnumerable<PreloadJob> preloadJobs, Action<PreloadJob> jobFinished, Action<PreloadJobQueue> completed)
        {
            this.preloadJobs = preloadJobs.ToList();
            this.jobFinished = jobFinished;
            this.completed = completed;
        }

        //Must be called on a thread with a message loop
        public void Start()
        {
            StartNextJob();
        }

        private void StartNextJob()
        {
            while (++currentJobIndex < preloadJobs.Count)
            {
                PreloadJob currentJob = preloadJobs[currentJobIndex];
                //A disconnected drive must not stop the jobs that follow
                List<string> existingFolderPaths = currentJob.FolderPaths.Where(folderPath => Directory.Exists(folderPath)).ToList();
                MissingFolderPaths.AddRange(currentJob.FolderPaths.Except(existingFolderPaths));
                if (existingFolderPaths.Count == 0) continue;

                string progressTitlePrefix = preloadJobs.Count > 1 ? currentJob.Name + " (" + (currentJobIndex + 1) + "/" + preloadJobs.Count + ") - " : "";
                try
                {
                    new ThumbnailsPreloader(currentJob, existingFolderPaths, progressTitlePrefix, FinishCurrentJob);
                    return; //Continues in FinishCurrentJob
                }
                catch (Exception exception)
                {
                    Error = exception;
                    IsStopped = true;
                    break;
                }
            }
            completed(this);
        }

        private void FinishCurrentJob(ThumbnailsPreloader finishedPreloader)
        {
            ProcessedFilesCount += finishedPreloader.processedItemsCount;
            FoundFilesCount += finishedPreloader.totalItemsCount;
            if (finishedPreloader.state == ThumbnailsPreloaderState.Done)
            {
                FinishedJobsCount++;
                jobFinished(preloadJobs[currentJobIndex]);
            }
            //The user can also cancel while the last file of a job is processed
            if (finishedPreloader.state != ThumbnailsPreloaderState.Done || (finishedPreloader.isCanceledByUser && currentJobIndex < preloadJobs.Count - 1))
            {
                IsStopped = true;
                completed(this);
                return;
            }
            StartNextJob();
        }
    }
}
