using Microsoft.AspNetCore.Http;
using SmartHome.BlockCode.AspNetCore.Models;

namespace SmartHome.BlockCode.AspNetCore.Formatters;

internal class BlockCodeProblemDetailsWriter : IProblemDetailsWriter
{
    public ValueTask WriteAsync(ProblemDetailsContext context)
    {
        var pd = BlockCodeProblemDetails.Cast(context.ProblemDetails);
        context.HttpContext.BlockCodeSerializer.Serialize(context.HttpContext.Response.Body,
            typeof(BlockCodeProblemDetails), pd);
        return ValueTask.CompletedTask;
    }

    public bool CanWrite(ProblemDetailsContext context)
    {
        var contentType = context.HttpContext.Request.GetTypedHeaders().ContentType;
        return contentType != null
               && (BlockCodeMediaTypeHeaders.ApplicationBlockCode.MatchesMediaType(contentType.MediaType)
                   || BlockCodeMediaTypeHeaders.TextBlockCode.MatchesMediaType(contentType.MediaType)
                   || BlockCodeMediaTypeHeaders.ApplicationProblemsBlockCode.MatchesMediaType(contentType.MediaType));
    }
}