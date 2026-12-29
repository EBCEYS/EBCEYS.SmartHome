using Ebceys.Tests.Infrastructure.IntegrationTests.WebApplication;
using Flurl.Http.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SmartHome.BlockCode.AspNetCore.Integration.Tests.TestServer;

public sealed class TestServerContext : ClientTestContext<TestServerClient, Startup>
{
    protected override TestWebApplicationFactory<Startup> CreateWebApplicationFactory()
    {
        return new TestServerWebFactory();
    }

    protected override TestServerClient CreateServiceClient(string baseAddress)
    {
        var cache = Services.GetRequiredService<IFlurlClientCache>();
        return new TestServerClient(cache, baseAddress);
    }
}