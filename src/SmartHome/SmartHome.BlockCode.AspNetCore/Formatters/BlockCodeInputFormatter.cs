using System.Text;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.Logging;
using SmartHome.BlockCode.Types;

namespace SmartHome.BlockCode.AspNetCore.Formatters;

internal class BlockCodeInputFormatter : TextInputFormatter
{
    public BlockCodeInputFormatter()
    {
        SupportedEncodings.Clear();
        SupportedEncodings.Add(BlockCodeCulture.Encoding);

        SupportedMediaTypes.Add(BlockCodeMediaTypeHeaders.ApplicationBlockCode);
        SupportedMediaTypes.Add(BlockCodeMediaTypeHeaders.ApplicationProblemsBlockCode);
        SupportedMediaTypes.Add(BlockCodeMediaTypeHeaders.TextBlockCode);
    }

    public override async Task<InputFormatterResult> ReadRequestBodyAsync(InputFormatterContext context,
        Encoding encoding)
    {
        try
        {
            await using var ms = new MemoryStream();
            await context.HttpContext.Request.Body.CopyToAsync(ms);
            ms.Seek(0, SeekOrigin.Begin);
            var model = context.HttpContext.BlockCodeSerializer.Deserialize(ms, context.ModelType);
            return await InputFormatterResult.SuccessAsync(model);
        }
        catch (System.Exception ex)
        {
            context.HttpContext.InputLogger.LogError(ex, "Failed to deserialize the request body");
            context.ModelState.AddModelError(context.ModelName, ex.Message);
            return await InputFormatterResult.FailureAsync();
        }
    }
}