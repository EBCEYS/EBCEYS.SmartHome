using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.Logging;
using SmartHome.BlockCode.AspNetCore.Models;
using SmartHome.BlockCode.Extensions;
using SmartHome.BlockCode.Types;
using static SmartHome.BlockCode.AspNetCore.Formatters.BlockCodeMediaTypeHeaders;

namespace SmartHome.BlockCode.AspNetCore.Formatters;

internal class BlockCodeOutputFormatter : TextOutputFormatter
{
    public BlockCodeOutputFormatter()
    {
        SupportedEncodings.Clear();
        SupportedEncodings.Add(BlockCodeCulture.Encoding);

        SupportedMediaTypes.Add(ApplicationBlockCode);
        SupportedMediaTypes.Add(ApplicationProblemsBlockCode);
        SupportedMediaTypes.Add(TextBlockCode);
    }

    public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
    {
        if (context.ObjectType is null || context.Object is null)
        {
            // empty response.
            return;
        }

        var obj = context.Object;
        var type = context.ObjectType;
        if (context.Object is ProblemDetails problems)
        {
            obj = BlockCodeProblemDetails.Cast(problems);
            type = typeof(BlockCodeProblemDetails);
        }

        try
        {
            var bytes = context.HttpContext.BlockCodeSerializer.SerializeToString(type, obj);
            await context.HttpContext.Response.WriteAsync(bytes, context.HttpContext.RequestAborted);
        }
        catch (System.Exception ex)
        {
            context.HttpContext.OutputLogger.LogError(ex, "Failed to serialize the response body");
            var pd = new BlockCodeProblemDetails
            {
                Title = "Failed to serialize the response body.",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError,
                Instance = context.HttpContext.Request.Path.Value
            };
            var bytes = context.HttpContext.BlockCodeSerializer.SerializeToString(pd);

            context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.HttpContext.Response.WriteAsync(bytes, context.HttpContext.RequestAborted);
        }
    }
}