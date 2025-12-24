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
                            "displayname": "<replace with displayname of sender od NULL if undefined>",
                            "email_address: "<replace with email address of sender>"
                        },
                        "to": {
                            "displayname": "<replace with displayname of recipient od NULL if undefined>",
                            "email_address: "<replace with email address of recipient>"
                        },
                        "subject": "<replace with subject of email>",
                        "keywords": [<replace with keywords found in message (max 5)>]
                    }
                }
            - any other document tyoe:
                {
                    "document_type": "<replace with document type>"
                }

            Output all data as JSON. 
            Important: Return ONLY the JSON object, no preamble, no markdown blocks like ```json.            
            """;
    }
}