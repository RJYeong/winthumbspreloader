using System;
using System.Collections.Generic;

namespace WinThumbsPreloader
{
    //Folders and options that are processed together in one run. Public, because XmlSerializer supports only public types.
    public class PreloadJob
    {
        public string Name = "";
        public List<string> FolderPaths = new List<string>();
        public bool IncludeSubfolders;
        public bool UseMultipleThreads;
        public bool RegenerateExisting; //Reads the source files again, even when their thumbnails are in the cache
        public bool IsQueued; //Checked in the saved jobs list
        public DateTime? LastRun; //Null until the job finishes for the first time
    }
}
