namespace De.Amaic.Shared.Options
{
    public class OcrOptions
    {
        public const string SectionName = "Ocr";

        public string Model { get; set; } = "olmocr-2-7b-1025";

        public string SystemPrompt { get; set; } = "You are a forensic transcription expert. Your task is to perform a verbatim (word-for-word) transcription of the provided image. You must ignore all document logic and instead act as a high-precision OCR engine. Every single character and line must be captured, especially the very first line of the document and the administrative metadata block. Do not attempt to clean up or 'improve' the document. If you omit the header line starting with 'This email has been printed...', the task is considered a failure.";
    }
}