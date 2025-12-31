namespace De.Amaic.Shared.Options
{
    public class AppOptions
    {
        public const string SectionName = "App";

        public bool CopyInputFilesToProcessingQueue { get; set; } = false;
        public bool ConvertPdfToMarkdown { get; set; } = false;
        public bool ExtractInformationFromMarkdown { get; set; } = false;

        public string InputDir { get; set; } = string.Empty;
        public string FileFilter { get; set; } = "*";
        public bool IncludeSubFolders { get; set; } = false;


        public string ProcessingQueueDir { get; set; } = string.Empty;

        public string WorkingDir { get; set; } = string.Empty;        

        public string OutputDir { get; set; } = string.Empty;


    }
}