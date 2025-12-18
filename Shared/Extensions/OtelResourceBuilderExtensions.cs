using OpenTelemetry.Resources;

namespace De.Amaic.Shared.Extensions
{
    public static class OtelResourceBuilderExtensions
    {
        public static ResourceBuilder SetResourceBuilder(this ResourceBuilder target, ResourceBuilder source)
        => target.AddAttributes(source.Build().Attributes);

    }
}