using System.Text.Json.Serialization;
using Microsoft.Extensions.VectorData;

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

        public static new IEnumerable<VectorStoreDataProperty> GetVectorStoreDataProperties()
        => [
            new VectorStoreDataProperty(EmailPropertyName.DateTime, typeof(string)) { IsIndexed = true },
            new VectorStoreDataProperty(EmailPropertyName.From, typeof(string)) { IsIndexed = true },
            new VectorStoreDataProperty(EmailPropertyName.To, typeof(string)) { IsIndexed = true },
            new VectorStoreDataProperty(EmailPropertyName.Keywords, typeof(string[])) { IsIndexed = true }
        ];

        public override Dictionary<string, object> GetPropertyValues()
        => base.GetPropertyValues().Concat(new Dictionary<string, object>
        {
            { EmailPropertyName.DateTime, DateTime.ToString("o") },
            { EmailPropertyName.From, From.EmailAddress },
            { EmailPropertyName.To, To.EmailAddress },
            { EmailPropertyName.Keywords, Keywords.ToArray() }
        })
        .ToDictionary(x => x.Key, x => x.Value);
    }

    public static class EmailPropertyName
    {
        public const string DateTime = "email_datetime";
        public const string From = "email_from";
        public const string To = "email_to";
        public const string Keywords = "email_keywords";
    }
}
