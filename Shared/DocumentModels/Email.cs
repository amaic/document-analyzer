using System.Text.Json.Serialization;

namespace De.Amaic.Shared.DocumentModels
{
    public class Email : DocumentModelBase
    {
        [JsonPropertyName("datetime")]
        public DateTimeOffset DateTime { get; set; }
        [JsonPropertyName("from")]
        public EmailContact From { get; set; } = new EmailContact();
        [JsonPropertyName("to")]
        public EmailContact To { get; set; } = new EmailContact();
        [JsonPropertyName("subject")]
        public string Subject { get; set; } = string.Empty;
        [JsonPropertyName("keywords")]
        public List<string> Keywords { get; set; } = [];

        public override string GetContent()
        => $"""
        This is an email from {From.Displayname} <{From.EmailAddress}> to {To.Displayname} <{To.EmailAddress}> sent on {DateTime:D} with the subject "{Subject}".
        Keywords associated with this email are: {string.Join(", ", Keywords)}.
        """;

        public override Dictionary<string, object> GetPropertyValues()
        => base.GetPropertyValues().Concat(new Dictionary<string, object>
        {
            { "Email_DateTime", DateTime },
            { "Email_From_Displayname", From.Displayname ?? "" },
            { "Email_From_EmailAddress", From.EmailAddress },
            { "Email_To_Displayname", To.Displayname ?? "" },
            { "Email_To_EmailAddress", To.EmailAddress },
            { "Email_Subject", Subject },
            { "Email_Keywords", Keywords }
        })
        .ToDictionary(x => x.Key, x => x.Value);
    }
}
