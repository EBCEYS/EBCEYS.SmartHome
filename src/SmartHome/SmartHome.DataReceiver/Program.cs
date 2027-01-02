using Ebceys.Infrastructure;
using Ebceys.Infrastructure.Models;
using JetBrains.Annotations;
using SmartHome.BlockCode.AspNetCore.Extensions;
using SmartHome.BlockCode.AspNetCore.Swagger;
using SmartHome.DataReceiver.BoundedContext;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SmartHome.DataReceiver;

[UsedImplicitly]
internal class Program
{
    public static async Task Main(string[] args)
    {
        await WebApplicationBase<Startup>.Create(args).Build(args).RunAsync();
    }
}

[UsedImplicitly]
internal class Startup(IConfiguration configuration) : ExtraStartupBase(configuration)
{
    protected override void ConfigureSwagger(SwaggerGenOptions options)
    {
        options.AddBlockCode();
        base.ConfigureSwagger(options);
    }

    protected override void ServicesConfiguration(IServiceCollection services)
    {
        services.AddBlockCode();
    }

    protected override void ConfigureMiddlewares(IApplicationBuilder app, IHostEnvironment env)
    {
        
    }

    protected override ServiceApiInfo ServiceApiInfo { get; init; } = new(DataReceiverRoutesDictionary.ServiceId,
        DataReceiverRoutesDictionary.BasePath, "The data from devices receiver.");
}