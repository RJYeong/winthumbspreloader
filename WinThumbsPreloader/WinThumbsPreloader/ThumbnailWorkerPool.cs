using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace WinThumbsPreloader
{
    //Preloads one thumbnail at a time. Each worker thread creates, uses, and disposes its own instance.
    interface IThumbnailWorker : IDisposable
    {
        bool Preload(string filePath);
    }

    //Runs dedicated single-threaded apartment (STA) threads that read file paths from one shared queue.
    //Thumbnail handlers are apartment-threaded: when a multithreaded apartment (MTA) thread creates one, COM places it on
    //a single host STA thread, so the extraction work of all callers runs one at a time. With an STA thread per worker,
    //each handler is created and runs on the thread of its worker.
    class ThumbnailWorkerPool
    {
        private readonly ConcurrentQueue<string> pendingFilePaths;
        private readonly Func<IThumbnailWorker> createThumbnailWorker;
        private readonly Action<string> fileStarted;
        private readonly Action<bool> fileFinished;
        private readonly ManualResetEvent allWorkersStopped = new ManualResetEvent(false);
        private readonly object workerCountLock = new object();

        private int targetWorkerCount;
        private int runningWorkerCount;
        private volatile bool isCanceled;

        //fileStarted and fileFinished are called on the worker threads. fileFinished receives true when the thumbnail was created.
        public ThumbnailWorkerPool(IEnumerable<string> filePaths, Func<IThumbnailWorker> createThumbnailWorker, Action<string> fileStarted, Action<bool> fileFinished)
        {
            pendingFilePaths = new ConcurrentQueue<string>(filePaths);
            this.createThumbnailWorker = createThumbnailWorker;
            this.fileStarted = fileStarted;
            this.fileFinished = fileFinished;
        }

        //Starts the missing workers. Surplus workers stop after they finish their current file.
        public void SetWorkerCount(int workerCount)
        {
            lock (workerCountLock)
            {
                targetWorkerCount = Math.Max(1, workerCount);
                while (runningWorkerCount < targetWorkerCount && HasPendingWork())
                {
                    Thread workerThread = new Thread(RunWorker);
                    workerThread.IsBackground = true; //Do not keep the process alive after cancellation
                    workerThread.Name = "Thumbnail worker";
                    workerThread.SetApartmentState(ApartmentState.STA);
                    try
                    {
                        workerThread.Start();
                    }
                    catch (OutOfMemoryException) when (runningWorkerCount > 0)
                    {
                        break; //Windows refused another thread, so continue with the workers that are running
                    }
                    runningWorkerCount++;
                }
                if (runningWorkerCount == 0) allWorkersStopped.Set();
            }
        }

        //Workers stop after they finish their current file
        public void Cancel()
        {
            isCanceled = true;
        }

        //Returns true when all files are processed, or when all workers have stopped after Cancel
        public bool WaitForCompletion(TimeSpan timeout)
        {
            return allWorkersStopped.WaitOne(timeout);
        }

        private bool HasPendingWork()
        {
            return !isCanceled && !pendingFilePaths.IsEmpty;
        }

        private void RunWorker()
        {
            bool isRetired = false;
            try
            {
                using (IThumbnailWorker thumbnailWorker = createThumbnailWorker())
                {
                    string filePath;
                    while (!isCanceled && !(isRetired = TryRetire()) && pendingFilePaths.TryDequeue(out filePath))
                    {
                        bool isSuccessful = false;
                        try
                        {
                            fileStarted(filePath);
                            isSuccessful = thumbnailWorker.Preload(filePath);
                        }
                        catch (Exception) { } // Continue with the next file
                        finally
                        {
                            fileFinished(isSuccessful);
                        }
                    }
                }
            }
            catch (Exception) { } // The remaining workers continue
            finally
            {
                if (!isRetired) MarkWorkerStopped();
            }
        }

        //Checks and updates the count in one step, so that two surplus workers cannot both take the same place
        private bool TryRetire()
        {
            lock (workerCountLock)
            {
                if (runningWorkerCount <= targetWorkerCount) return false;
                runningWorkerCount--;
                return true;
            }
        }

        private void MarkWorkerStopped()
        {
            lock (workerCountLock)
            {
                runningWorkerCount--;
                if (runningWorkerCount == 0) allWorkersStopped.Set();
            }
        }
    }
}
