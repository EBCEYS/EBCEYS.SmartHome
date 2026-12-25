using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace SmartHome.BlockCode.AspNetCore.Formatters;

internal static class HttpContextExtensions
{
    extension(HttpContext context)
    {
        public IBlockCodeSerializer BlockCodeSerializer
        {
            get
            {
                var serializer = context.RequestServices.GetService<IBlockCodeSerializer>();
                if (serializer == null)
                {
                    throw new InvalidOperationException("The block-code serializer hasn't been registered.");
                }

                return serializer;
            }
        }

        public ILogger<BlockCodeOutputFormatter> OutputLogger =>
            context.RequestServices.GetRequiredService<ILogger<BlockCodeOutputFormatter>>();

        public ILogger<BlockCodeInputFormatter> InputLogger =>
            context.RequestServices.GetRequiredService<ILogger<BlockCodeInputFormatter>>();
    }
}