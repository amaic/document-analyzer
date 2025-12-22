// namespace De.Amaic.Shared.Options
// {
//     public class ChatClientOptions
//     {
//         public const string SectionName = "ChatClient";

//         public string SystemPrompt { get; set; } = "Attached is one page of a document that you must process. Just return the plain text representation of this document as if you were reading it naturally. Convert equations to LateX and tables to HTML.\nIf there are any figures or charts, label them with the following markdown syntax ![Alt text describing the contents of the figure](page_startx_starty_width_height.png)\nReturn your output as markdown, with a front matter section on top specifying values for the primary_language, is_rotation_valid, rotation_correction, is_table, and is_diagram parameters.";
//         public string ConvertPngToMarkdownPrompt { get; set; } = "";
//     }

// }

// // "You are a forensic transcription expert. Your task is to perform a verbatim (word-for-word) transcription of the provided image. You must ignore all document logic and instead act as a high-precision OCR engine. Every single character and line must be captured, especially the very first line of the document and the administrative metadata block. Do not attempt to clean up or 'improve' the document. If you omit the header line starting with 'This email has been printed...', the task is considered a failure."
// // "Attached is one page of a document that you must process. Just return the plain text representation of this document as if you were reading it naturally. Convert equations to LateX and tables to HTML.\nIf there are any figures or charts, label them with the following markdown syntax ![Alt text describing the contents of the figure](page_startx_starty_width_height.png)\nReturn your output as markdown, with a front matter section on top specifying values for the primary_language, is_rotation_valid, rotation_correction, is_table, and is_diagram parameters."