using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinThumbsPreloader
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения. (The main entry point for the application.)
        /// </summary>
        [STAThread]
        static void Main(string[] arguments)
        {
            /*
            //Test culture
            System.Globalization.CultureInfo culture = new System.Globalization.CultureInfo("en-US");
            System.Globalization.CultureInfo.DefaultThreadCurrentCulture = culture;
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = culture;
            System.Threading.Thread.CurrentThread.CurrentCulture = culture;
            System.Threading.Thread.CurrentThread.CurrentUICulture = culture;
            */
            if (arguments.Length == 0)
            {
                //The extensions list is read from the current directory, and the About window saves it next to the executable
                Directory.SetCurrentDirectory(Application.StartupPath);
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
                return;
            }

            Options options = new Options(arguments);
            if (options.badArguments)
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new AboutForm());
            }
            else if (options.benchmark)
            {
                RunBenchmark(options);
            }
            else
            {
                new ThumbnailsPreloader(options.path, options.includeNestedDirectories, options.silentMode, options.multithreaded);
                Application.Run();
            }
        }

        private static void RunBenchmark(Options options)
        {
            //Use the same priority as normal processing
            using (Process currentProcess = Process.GetCurrentProcess())
                currentProcess.PriorityClass = ProcessPriorityClass.BelowNormal;

            Task<string> benchmarkTask = Task.Run(() =>
            {
                List<string> filePaths = new List<string>();
                foreach (Tuple<int, List<string>> itemsCount in new DirectoryScanner(options.path, options.includeNestedDirectories).GetItemsCount())
                {
                    filePaths = itemsCount.Item2;
                }
                return new ThumbnailBenchmark(filePaths).Run();
            });
            //Some thumbnail handlers run on the main thread, so it must process messages while it waits
            while (!((IAsyncResult)benchmarkTask).AsyncWaitHandle.WaitOne(20)) Application.DoEvents();

            string report = benchmarkTask.GetAwaiter().GetResult();
            string reportPath = Path.Combine(Path.GetTempPath(), "WinThumbsPreloader-benchmark.txt");
            File.WriteAllText(reportPath, report);
            if (!options.silentMode) MessageBox.Show(report + Environment.NewLine + "Saved to: " + reportPath, "WinThumbsPreloader");
        }
    }
}
