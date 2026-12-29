using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace WinThumbsPreloader
{
    //Reads and writes the saved jobs in the order in which they are listed
    class PreloadJobStore
    {
        private readonly string jobsFilePath;
        private readonly XmlSerializer jobsSerializer = new XmlSerializer(typeof(List<PreloadJob>), new XmlRootAttribute("PreloadJobs"));

        private Exception readError; //Set when the file exists but could not be opened

        public static string DefaultFilePath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WinThumbsPreloader", "jobs.xml"); }
        }

        public PreloadJobStore(string jobsFilePath)
        {
            this.jobsFilePath = jobsFilePath;
        }

        //Throws InvalidOperationException when the file is damaged. The damaged file is kept as a copy, because the next save replaces it.
        public List<PreloadJob> Load()
        {
            if (!File.Exists(jobsFilePath)) return new List<PreloadJob>();
            try
            {
                using (FileStream jobsStream = File.OpenRead(jobsFilePath)) return (List<PreloadJob>)jobsSerializer.Deserialize(jobsStream);
            }
            catch (InvalidOperationException)
            {
                File.Copy(jobsFilePath, jobsFilePath + ".damaged", true);
                throw;
            }
            catch (Exception exception)
            {
                readError = exception;
                throw;
            }
        }

        public void Save(List<PreloadJob> preloadJobs)
        {
            if (readError != null) throw new IOException(readError.Message, readError); //Do not replace jobs that were never loaded
            Directory.CreateDirectory(Path.GetDirectoryName(jobsFilePath));
            //Write to a temporary file first, so that a failed write does not damage the saved jobs
            string temporaryFilePath = jobsFilePath + ".tmp";
            using (FileStream jobsStream = File.Create(temporaryFilePath)) jobsSerializer.Serialize(jobsStream, preloadJobs);
            if (File.Exists(jobsFilePath)) File.Replace(temporaryFilePath, jobsFilePath, null);
            else File.Move(temporaryFilePath, jobsFilePath);
        }
    }
}
