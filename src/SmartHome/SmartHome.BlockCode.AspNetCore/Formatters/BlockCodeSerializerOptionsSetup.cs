using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using static SmartHome.BlockCode.AspNetCore.Formatters.BlockCodeMediaTypeHeaders;

namespace SmartHome.BlockCode.AspNetCore.Formatters;

/// <summary>
///     The block-code serializer options setup.
/// </summary>
internal sealed class BlockCodeSerializerOptionsSetup : IConfigureOptions<MvcOptions>
{
    /// <inheritdoc />
    public void Configure(MvcOptions options)
    {
        if (string.IsNullOrEmpty(options.FormatterMappings.GetMediaTypeMappingForFormat(Format)))
        {
            options.FormatterMappings.SetMediaTypeMappingForFormat(Format, ApplicationBlockCode);
        }

        var input = new BlockCodeInputFormatter();
        options.InputFormatters.Add(input);
        var output = new BlockCodeOutputFormatter();
        options.OutputFormatters.Add(output);
        options.Filters.Add<BlockCodeExceptionFilter>();
    }
}