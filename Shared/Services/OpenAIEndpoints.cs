using System.Net.Http.Json;
using System.Text.Json;
using De.Amaic.Shared.Dtos;
using De.Amaic.Shared.Extensions;
using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Types;
using Microsoft.Extensions.Logging;

namespace De.Amaic.Shared.Services
{
    public class OpenAIEndpoints(
        ILogger<OpenAIEndpoints> logger,
        IHttpClientFactory httpClientFactory
    ) : IOpenAIEndpoints
    {
        public const string UrlSubPath_Models = "/models";

        // public const string Completions = "/v1/completions";
        // public const string ChatCompletions = "/v1/chat/completions";
        // public const string Edits = "/v1/edits";
        // public const string ImagesGenerations = "/v1/images/generations";
        // public const string ImagesEdits = "/v1/images/edits";
        // public const string ImagesVariations = "/v1/images/variations";
        // public const string Embeddings = "/v1/embeddings";
        // public const string AudioTranscriptions = "/v1/audio/transcriptions";
        // public const string AudioTranslations = "/v1/audio/translations";
        // public const string Files = "/v1/files";
        // public const string FineTunes = "/v1/fine-tunes";
        // public const string Moderations = "/v1/moderations";


        public static readonly JsonSerializerOptions JsonSerializerOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            AllowTrailingCommas = true
        };

        public async Task<Model[]?> GetModels(CancellationToken cancellationToken = default)
        {
            logger.LogDebug(LogMessages.Info.EnteringMethod, nameof(GetModels));

            using var activity = Globals.TracerProviderSource.StartActivity(nameof(GetModels));

            using var client = httpClientFactory.CreateClient(Globals.HttpClientFactory_OpenAIClient);

            var response = await client.GetAsync(UrlSubPath_Models, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var dto = await response.Content.ReadFromJsonAsync<ListDto<ModelDto>>(JsonSerializerOptions, cancellationToken);
                if (dto != null)
                {
                    return dto.ToModelArray();
                }
                else
                {
                    logger.LogError(LogMessages.Error.DeserializingFailure, nameof(GetModels));
                }
            }
            else
            {
                logger.LogError(LogMessages.Error.StatusCodeFailure, (int)response.StatusCode, nameof(GetModels));
            }

            return null;
        }
    }
}