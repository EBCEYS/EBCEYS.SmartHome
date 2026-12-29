using Ebceys.Tests.Infrastructure.IntegrationTests.WebApplication;
using Microsoft.Extensions.DependencyInjection;

namespace SmartHome.BlockCode.AspNetCore.Integration.Tests.TestServer;

public sealed class TestServerWebFactory : TestWebApplicationFactory<Startup>
{
    public override string ServiceId => RoutesDictionary.ServiceId;

    protected override void ConfigureTestServices(IServiceCollection services)
    { }
}