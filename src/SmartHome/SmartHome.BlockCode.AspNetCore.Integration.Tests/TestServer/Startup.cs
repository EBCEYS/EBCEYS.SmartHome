using Ebceys.Infrastructure;
using Ebceys.Infrastructure.Extensions;
using Ebceys.Infrastructure.Middlewares;
using Ebceys.Infrastructure.Models;
using Flurl.Http.Configuration;
using JetBrains.Annotations;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using SmartHome.BlockCode.AspNetCore.Attributes;
using SmartHome.BlockCode.AspNetCore.Extensions;
using SmartHome.BlockCode.AspNetCore.Formatters;

namespace SmartHome.BlockCode.AspNetCore.Integration.Tests.TestServer;

[UsedImplicitly]
public class Startup(IConfiguration configuration) : ExtraStartupBase(configuration)
{
    protected override Action<HttpLoggingOptions>? HttpContextLogging { get; } = o =>
    {
        o.LoggingContentTypes =
        [
            BlockCodeMediaTypeHeaders.ApplicationBlockCode.ToString(),
            BlockCodeMediaTypeHeaders.TextBlockCode.ToString(),
            BlockCodeMediaTypeHeaders.ApplicationProblemsBlockCode.ToString()
        ];
        o.LogLevelToLogBodies = LogLevel.Trace;
    };

    protected override ServiceApiInfo ServiceApiInfo { get; init; } =
        new(RoutesDictionary.ServiceId, RoutesDictionary.BasePath, RoutesDictionary.ServiceId);

    protected override void ServicesConfiguration(IServiceCollection services)
    {
        services.AddSerilog(c =>
            c.WriteTo.Console(
                    outputTemplate:
                    "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext} - {Message:lj}{NewLine}{Exception}")
                .MinimumLevel.Verbose());
        services.AddBlockCode();
        services.TryAddSingleton<IFlurlClientCache>(sp =>
        {
            var cache = new FlurlClientCache();
            var middlewares = sp.GetServices<Func<DelegatingHandler>>();
            cache.WithDefaults(c => middlewares.Foreach(x => c.AddMiddleware(x)));
            return cache;
        });
    }

    protected override void ConfigureMiddlewares(IApplicationBuilder app, IHostEnvironment env)
    {
        app.UseBlockCode();
        app.UseEndpoints(e =>
        {
            e.MapGet("some", async context => { await context.Response.WriteAsync("Hello World!"); })
                .WithMetadata(new BlockCodeConsumesAttribute());
        });
    }
}