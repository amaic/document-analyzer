namespace De.Amaic.Shared.Options
{
    public class InformationExtractionOptions
    {
        public const string SectionName = "InformationExtraction";

        public string Model { get; set; } = "qwen/qwen3-32b";

        public string Prompt { get; set; } = """
            First step: identify "document_type".
            If "document_type" is:
            - "email" then output: 
                {
                    "document_type": "email",
                    "properties": {
                        "datetime": "<replace with datetime of email>"
                        "from": {
                            "displayname": "<replace with displayname of sender or NULL if undefined>",
                            "email_address: "<replace with email address of sender>"
                        },
                        "to": {
                            "displayname": "<replace with displayname of recipient or NULL if undefined>",
                            "email_address: "<replace with email address of recipient>"
                        },
                        "subject": "<replace with subject of email>",
                        "keywords": [<replace with keywords found in message (max 5)>]
                    }
                }
            - "invoice" then output: 
                {
                    "document_type": "invoice",
                    "properties": {
                        "datetime": "<replace with datetime of invoice>"
                        "invoice_number": "<replace with invoice number>",
                        "customer_number": "<replace with customer number>",
                        "issuer": "<replace with address of invoice issuer>",
                        "recipient": "<replace with address of invoice recipient>",
                        "items": [<replace with invoice items. properties of an item: "position","description","quantity","unit_price","total">],
                        "net_price": "<replace with invoice net price>",
                        "gross_price": "<replace with invoice gross price>",
                        "vat": "<replace with invoice value added tax>"
                    }
                }
            - for any other "document_type" output must be:
                {
                    "document_type": "<replace with document type>"
                }

            Output all data as JSON. 
            Date and time must follow ISO 8601 notation.
            If the time zone is not explicitly stated, deduce it from the language used.
            Numbers must be in US format. 
            Important: Return ONLY the JSON object, no preamble, no markdown blocks like ```json.            
            """;
    }
}