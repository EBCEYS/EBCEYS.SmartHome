using JetBrains.Annotations;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using SmartHome.BlockCode.AspNetCore.Formatters;

namespace SmartHome.BlockCode.AspNetCore.Extensions;

/// <summary>
///     The ASP.NET Core service configuration extensions.
/// </summary>
[PublicAPI]
public static class ServiceConfigurationExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        ///     Adds the block-code dependencies to the service collection.
        /// </summary>
        public void AddBlockCode(Action<BlockCodeSerializerOptions>? optsConfigure = null)
        {
            var optsBuilder = services.AddOptions<BlockCodeSerializerOptions>();
            if (optsConfigure != null)
            {
                optsBuilder.Configure(optsConfigure);
            }

            services.TryAddSingleton<IBlockCodeSerializer>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<BlockCodeSerializerOptions>>();
                return new BlockCodeSerializer(options.Value);
            });
            services.AddSingleton<IProblemDetailsWriter, BlockCodeProblemDetailsWriter>();

            services.TryAddEnumerable(ServiceDescriptor
                .Transient<IConfigureOptions<MvcOptions>, BlockCodeSerializerOptionsSetup>());
        }
    }

    extension(IApplicationBuilder app)
    {
        /// <summary>
        ///     Adds the block-code middlewares to the application builder.
        /// </summary>
        public void UseBlockCode()
        { }
    }
}