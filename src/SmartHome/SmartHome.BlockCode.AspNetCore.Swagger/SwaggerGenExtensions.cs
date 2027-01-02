using JetBrains.Annotations;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using SmartHome.BlockCode.AspNetCore.Formatters;
using SmartHome.BlockCode.AspNetCore.Swagger.Extensions;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SmartHome.BlockCode.AspNetCore.Swagger;

/// <summary>
///     The <see cref="SwaggerGenOptions" /> extensions.
/// </summary>
[PublicAPI]
public static class SwaggerGenExtensions
{
    extension(SwaggerGenOptions opt)
    {
        /// <summary>
        ///     Adds the block-code configuration to <see cref="SwaggerGenOptions" />.
        /// </summary>
        public void AddBlockCode()
        {
            opt.OperationFilter<BlockCodeOperationFilter>();
        }
    }
}

/// <summary>
///     The block-code operation filter.
/// </summary>
[PublicAPI]
public sealed class BlockCodeOperationFilter : IOperationFilter
{
    private static readonly string[] MediaTypes =
    [
        BlockCodeMediaTypeHeaders.ApplicationBlockCode.ToString(),
        BlockCodeMediaTypeHeaders.ApplicationProblemsBlockCode.ToString(),
        BlockCodeMediaTypeHeaders.TextBlockCode.ToString()
    ];

    private static readonly OpenApiSchema OpenApiSchema = new()
    {
        Type = JsonSchemaType.Number,
        Format = "BlockCode"
    };

    /// <inheritdoc />
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var bodyParam = context.ApiDescription.ParameterDescriptions
            .FirstOrDefault(p => p.Source.Id == "Body");

        foreach (var mediaType in MediaTypes)
        {
            FormatRequest(mediaType);
        }

        if (operation.Responses is null)
        {
            return;
        }

        foreach (var responseType in context.ApiDescription.SupportedResponseTypes)
        {
            if (responseType.Type == null)
            {
                continue;
            }

            var statusCode = responseType.StatusCode.ToString();

            foreach (var mediaType in MediaTypes)
            {
                FormatResponse(statusCode, responseType, mediaType);
            }
        }

        return;

        void FormatRequest(string mediaType)
        {
            if (operation.RequestBody?.Content?.TryGetValue(mediaType, out var requestMediaType) == true
                && bodyParam?.Type != null)
            {
                FillMediaType(requestMediaType, bodyParam.Type, mediaType);
            }
        }

        void FormatResponse(string statusCode, ApiResponseType responseType, string contentType)
        {
            if (responseType.Type != null &&
                operation.Responses.TryGetValue(statusCode, out var openApiResponse) &&
                openApiResponse.Content?.TryGetValue(contentType, out var mediaTypeObj) == true)
            {
                FillMediaType(mediaTypeObj, responseType.Type, contentType);
            }
        }
    }

    private static void FillMediaType(OpenApiMediaType requestMediaType, Type type, string contentType)
    {
        requestMediaType.Schema = OpenApiSchema;
        requestMediaType.Encoding = new Dictionary<string, OpenApiEncoding>
        {
            {
                "ASCII", new OpenApiEncoding
                {
                    Explode = true,
                    AllowReserved = false,
                    ContentType = contentType,
                    Style = ParameterStyle.Simple
                }
            }
        };
        requestMediaType.Example = type.GenerateExample();
    }
}