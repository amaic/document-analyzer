using De.Amaic.Shared.Extensions;
using De.Amaic.Shared.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace De.Amaic.Shared.Services
{
    public static class Tester
    {
        public static async Task RunTest1(IServiceProvider serviceProvider)
        {
            var openAIEndpoints = serviceProvider.GetRequiredService<IOpenAIEndpoints>();

            var models = await openAIEndpoints.GetModels();
        }
    }
}