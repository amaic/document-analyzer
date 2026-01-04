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
            email.DocumentIdentifier.Should().BeEmpty();
            email.DateTime.Should().Be(DateTimeOffset.Parse("2025-12-29T00:00:00+01:00"));
            email.From.Displayname.Should().Be("Alexander Müller");
            email.From.EmailAddress.Should().Be("alexander.mueller@example.com");
            email.To.Displayname.Should().BeNull();
            email.To.EmailAddress.Should().Be("schneider@firma-consult.de");
            email.Subject.Should().Be("Rückfrage zum Projektstatus und weiteren Vorgehen");
            email.Keywords.Should().BeEquivalentTo(["Projektstatus", "Vorgehen", "Meilensteine", "Zeitplan", "Abstimmungsgespräch", "Zusammenarbeit"]);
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
            invoice.DocumentIdentifier.Should().BeEmpty();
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
            var others = result.Should().BeOfType<Others>().Subject;
            others.DocumentType.Should().Be("story");
            others.DocumentIdentifier.Should().BeEmpty();
            others.Summary.Should().Be("Clara wandert durch die Felder und erreicht ein kleines Dorf, in dem sie sich neuen Möglichkeiten öffnet. Mit jeder Bewegung ihrer Füße nähert sie sich nicht nur einer Unterkunft, sondern auch der Auseinandersetzung mit sich selbst.");
            others.Keywords.Should().BeEquivalentTo([
                "Clara",
                "Wandern",
                "Dorf",
                "Erinnerung",
                "Bruder",
                "Spannung",
                "Fluss",
                "Gasthaus",
                "Neubeginn",
                "Selbstfindung"
            ]);
        }
    }
}