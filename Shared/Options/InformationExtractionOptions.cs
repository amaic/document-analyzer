namespace De.Amaic.Shared.Options
{
    public class InformationExtractionOptions
    {
        public const string SectionName = "InformationExtraction";

        public string Model { get; set; } = "qwen/qwen3-32b";

        public string Prompt { get; set; } = """
            First step: identify document_type.
            If document_type is:
            - email: 
                properties:
                * datetime
                * from
                * to
                * subject
                * keywords (max 5)
            - invoice:
                properties:
                * invoice_number
                * invoice_date
                * due_date
                * total_amount
                * vendor_name
                
            Output all data as JSON.
            Email is complex type: displayname, email address
            """;
    }
}