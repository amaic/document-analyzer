using System.Reflection;
using System.Text.Json;
using De.Amaic.Shared.DocumentModels;
using FluentAssertions;

namespace Tests.Serialization
{
    public class DocumentModelConverterSpecs
    {
        [Fact]
        public async Task Json_email_should_deserialize_correctly()
        {
            // Arrange  
            using var emailJson = Assembly.GetExecutingAssembly().GetManifestResourceStream("Tests.Resources.email.json") ?? throw new InvalidDataException();

            // Act
            var result = await JsonSerializer.DeserializeAsync<DocumentModelBase>(emailJson);

            // Assert
            var email = result.Should().BeOfType<Email>().Subject;
            email.DocumentType.Should().Be("email");
            email.DocumentName.Should().Be("Beispiel E-Mail");
            email.DocumentIdentifier.Should().Be("c48a4c80-65ba-461e-9087-e15ea65a96d0");
            email.DateTime.Should().Be(DateTimeOffset.Parse("2025-12-29T00:00:00+01:00"));
            email.From.Displayname.Should().Be("Alexander Müller");
            email.From.EmailAddress.Should().Be("alexander.mueller@example.com");
            email.To.Displayname.Should().BeNull();
            email.To.EmailAddress.Should().Be("schneider@firma-consult.de");
            email.Subject.Should().Be("Rückfrage zum Projektstatus und weiteren Vorgehen");
            email.Keywords.Should().BeEquivalentTo(["Projektstatus", "Meilensteine", "Zeitplan", "Abstimmungsgespräch", "Kommunikation", "Zusammenarbeit"]);
        }

        [Fact]
        public async Task Json_invoice_should_deserialize_correctly()
        {
            // Arrange  
            using var invoiceJson = Assembly.GetExecutingAssembly().GetManifestResourceStream("Tests.Resources.invoice.json") ?? throw new InvalidDataException();

            // Act
            var result = await JsonSerializer.DeserializeAsync<DocumentModelBase>(invoiceJson);

            // Assert
            var invoice = result.Should().BeOfType<Invoice>().Subject;
            invoice.DocumentType.Should().Be("invoice");
            invoice.DocumentName.Should().Be("Beispielrechnung");
            invoice.DocumentIdentifier.Should().Be("c8f2be0d-590a-4836-8abd-31186ac7761f");
            invoice.InvoiceDate.Should().Be(DateTimeOffset.Parse("2025-12-29T00:00:00+01:00"));
            invoice.InvoiceNumber.Should().Be("2025-1047");
            invoice.CustomerNumber.Should().Be("58721");
            invoice.Issuer.Should().Be("Musterfirma GmbH\nHauptstraße 12\n80331 München\nTelefon: 089 / 123456\nE-Mail: info@musterfirma.de\nUSt-IdNr.: DE123456789");
            invoice.Recipient.Should().Be("Alexander Müller\nLindenweg 8\n80995 München");
            invoice.NetPrice.Should().Be(1130.00m);
            invoice.GrossPrice.Should().Be(1344.70m);
            invoice.Vat.Should().Be(214.70m);
            invoice.Currency.Should().Be("EUR");
            invoice.Items.Should().HaveCount(3);
            invoice.Items[0].Position.Should().Be("1");
            invoice.Items[0].Description.Should().Be("Webdesign – Konzept & Layout");
            invoice.Items[0].Quantity.Should().Be(1m);
            invoice.Items[0].UnitPrice.Should().Be(450.0m);
            invoice.Items[0].Total.Should().Be(450.0m);
            invoice.Items[1].Position.Should().Be("2");
            invoice.Items[1].Description.Should().Be("Umsetzung der Website (5 Seiten)");
            invoice.Items[1].Quantity.Should().Be(5m);
            invoice.Items[1].UnitPrice.Should().Be(120.0m);
            invoice.Items[1].Total.Should().Be(600.0m);
            invoice.Items[2].Position.Should().Be("3");
            invoice.Items[2].Description.Should().Be("Wartung & Support (Monat Dezember)");
            invoice.Items[2].Quantity.Should().Be(1m);
            invoice.Items[2].UnitPrice.Should().Be(80.0m);
            invoice.Items[2].Total.Should().Be(80.0m);
        }

        [Fact]
        public async Task Json_others_should_deserialize_correctly()
        {
            // Arrange  
            using var storyJson = Assembly.GetExecutingAssembly().GetManifestResourceStream("Tests.Resources.story.json") ?? throw new InvalidDataException();

            // Act
            var result = await JsonSerializer.DeserializeAsync<DocumentModelBase>(storyJson);

            // Assert
            var others = result.Should().BeOfType<Miscellaneous>().Subject;
            others.DocumentType.Should().Be("story");
            others.DocumentName.Should().Be("Beispieldokument");
            others.DocumentIdentifier.Should().Be("349757f1-bc91-45c6-ac03-096923e62cc9");
            others.Summary.Should().Be("Clara ist auf einer Reise ohne klare Richtung, getrieben von der Suche nach Antworten und innem Frieden. Auf ihrem Weg zum Dorf trifft sie auf Menschen, die ihr leises Willkommen senden. Schlie\u00DFlich betritt sie ein Gasthaus in der Hoffnung auf einen Moment des Abschlusses, bevor sie ihre Reise fortsetzt.");
            others.Keywords.Should().BeEquivalentTo([
                "Reise",
                "Dorf",
                "Fluss",
                "Gasthaus",
                "Erinnerung",
                "Entscheidung",
                "Bruder",
                "Kindheit",
                "Nebel",
                "Wärme"
            ]);
        }
    }
}