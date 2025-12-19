using System.Diagnostics;

namespace De.Amaic.Shared
{
    public static class Globals
    {
        public const string HttpClientFactory_OpenAIClient = "OpenAIClient";

        public const string TracerProviderSourceName = "De.Amaic.Shared";
        public static readonly ActivitySource TracerProviderSource = new(TracerProviderSourceName);
    }
}