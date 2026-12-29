using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SmartHome.BlockCode.AspNetCore.Models;

namespace SmartHome.BlockCode.AspNetCore.Formatters;

internal sealed class BlockCodeExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var accepts = context.HttpContext.Request.GetTypedHeaders().Accept;
        if (accepts.Contains(BlockCodeMediaTypeHeaders.ApplicationBlockCode) ||
            accepts.Contains(BlockCodeMediaTypeHeaders.TextBlockCode) ||
            accepts.Contains(BlockCodeMediaTypeHeaders.ApplicationProblemsBlockCode))
        {
            var problemDetails = new BlockCodeProblemDetails
            {
                Title = "An unhandled exception occurred.",
                Detail = context.Exception.Message,
                Status = 500,
                Instance = context.HttpContext.Request.Path.Value
            };

            context.Result = new ObjectResult(problemDetails)
            {
                StatusCode = 500,
                DeclaredType = typeof(BlockCodeProblemDetails)
            };
            context.ExceptionHandled = true;
        }
    }
}