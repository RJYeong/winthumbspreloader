using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace WinThumbsPreloader
{
    //Compares the previous threading model (Parallel.ForEach on MTA threads) with dedicated STA threads.
    //Must be started from a thread pool thread, because Parallel.ForEach also uses the calling thread.
    class ThumbnailBenchmark
    {
        private static readonly int[] workerCounts = { 1, 4, 8, 16, 32 };
        private static readonly TimeSpan maximumRunDuration = TimeSpan.FromSeconds(6);
        private const int WarmUpFileCount = 8;
        private const int RecommendedFilesPerRun = 500;

        private class BenchmarkResult
        {
            public string ModelName;
            public int WorkerCount;
            public int SuccessfulCount;
            public int FailedCount;
            public TimeSpan Elapsed;

            public double ImagesPerSecond
            {
                get { return Elapsed.TotalSeconds > 0 ? SuccessfulCount / Elapsed.TotalSeconds : 0; }
            }
        }

        private readonly List<string> filePaths;

        public ThumbnailBenchmark(List<string> filePaths)
        {
            this.filePaths = filePaths;
        }

        public string Run()
        {
            int runCount = workerCounts.Length * 2;
            if (filePaths.Count < WarmUpFileCount + runCount)
            {
                return "The benchmark needs at least " + (WarmUpFileCount + runCount) + " files. Found: " + filePaths.Count + ".";
            }

            //Load the thumbnail handlers before the first timed run
            RunStaModel(filePaths.Take(WarmUpFileCount).ToList(), 1);

            //Each run gets its own files, because a second read of the same file comes from memory and not from the disk.
            //Files are dealt out in turn, so that every run gets a similar mix of folders and file sizes.
            List<string>[] filePathsByRun = Enumerable.Range(0, runCount).Select(runIndex => new List<string>()).ToArray();
            for (int fileIndex = WarmUpFileCount; fileIndex < filePaths.Count; fileIndex++)
            {
                filePathsByRun[fileIndex % runCount].Add(filePaths[fileIndex]);
            }

            List<BenchmarkResult> benchmarkResults = new List<BenchmarkResult>();
            foreach (int workerCount in workerCounts)
            {
                benchmarkResults.Add(RunPreviousModel(filePathsByRun[benchmarkResults.Count], workerCount));
                benchmarkResults.Add(RunStaModel(filePathsByRun[benchmarkResults.Count], workerCount));
            }
            return CreateReport(benchmarkResults, filePathsByRun.Min(runFilePaths => runFilePaths.Count));
        }

        private static BenchmarkResult RunPreviousModel(List<string> runFilePaths, int workerCount)
        {
            BenchmarkResult benchmarkResult = new BenchmarkResult { ModelName = "Previous", WorkerCount = workerCount };
            Stopwatch runStopwatch = Stopwatch.StartNew();
            Parallel.ForEach(
                runFilePaths,
                new ParallelOptions { MaxDegreeOfParallelism = workerCount },
                (filePath, loopState) =>
                {
                    if (runStopwatch.Elapsed >= maximumRunDuration)
                    {
                        loopState.Stop();
                        return;
                    }
                    bool isSuccessful = false;
                    try
                    {
                        isSuccessful = ThumbnailPreloader.PreloadThumbnail(filePath, true);
                    }
                    catch (Exception) { } // Counted as failed
                    CountFile(benchmarkResult, isSuccessful);
                });
            benchmarkResult.Elapsed = runStopwatch.Elapsed;
            return benchmarkResult;
        }

        private static BenchmarkResult RunStaModel(List<string> runFilePaths, int workerCount)
        {
            BenchmarkResult benchmarkResult = new BenchmarkResult { ModelName = "STA", WorkerCount = workerCount };
            ThumbnailWorkerPool workerPool = new ThumbnailWorkerPool(
                runFilePaths,
                () => new ThumbnailPreloader(true),
                filePath => { },
                isSuccessful => CountFile(benchmarkResult, isSuccessful));
            Stopwatch runStopwatch = Stopwatch.StartNew();
            workerPool.SetWorkerCount(workerCount);
            if (!workerPool.WaitForCompletion(maximumRunDuration))
            {
                //As in the previous model, files already started are finished and are included in the time
                workerPool.Cancel();
                workerPool.WaitForCompletion(Timeout.InfiniteTimeSpan);
            }
            benchmarkResult.Elapsed = runStopwatch.Elapsed;
            return benchmarkResult;
        }

        private static void CountFile(BenchmarkResult benchmarkResult, bool isSuccessful)
        {
            if (isSuccessful) Interlocked.Increment(ref benchmarkResult.SuccessfulCount);
            else Interlocked.Increment(ref benchmarkResult.FailedCount);
        }

        private static string CreateReport(List<BenchmarkResult> benchmarkResults, int smallestRunFileCount)
        {
            StringBuilder report = new StringBuilder();
            report.AppendLine("Logical processors: " + Environment.ProcessorCount);
            report.AppendLine("Previous = Parallel.ForEach on MTA threads. STA = dedicated STA threads.");
            report.AppendLine();
            foreach (BenchmarkResult benchmarkResult in benchmarkResults)
            {
                report.AppendLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0,-8} {1,2} workers: {2,8:F1} images/s ({3} created, {4} failed, {5:F1} s)",
                    benchmarkResult.ModelName,
                    benchmarkResult.WorkerCount,
                    benchmarkResult.ImagesPerSecond,
                    benchmarkResult.SuccessfulCount,
                    benchmarkResult.FailedCount,
                    benchmarkResult.Elapsed.TotalSeconds));
            }
            report.AppendLine();
            report.AppendLine("Every run reads different files. Files that Windows already holds in memory are read faster and distort the result.");
            if (smallestRunFileCount < RecommendedFilesPerRun)
            {
                report.AppendLine("Only " + smallestRunFileCount + " files were available for each run. Use a folder with more files for a reliable result.");
            }
            return report.ToString();
        }
    }
}
