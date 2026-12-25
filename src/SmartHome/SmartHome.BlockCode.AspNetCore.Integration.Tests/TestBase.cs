using SmartHome.BlockCode.AspNetCore.Integration.Tests.TestServer;

namespace SmartHome.BlockCode.AspNetCore.Integration.Tests;

public abstract class TestBase
{
    protected TestServerContext Context { get; private set; } = null!;

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        Context = InitializeContext();
    }

    /*[SetUp]
    public async Task Setup()
    {
        await Context.CreateServiceSystemClient()
            .HealthCheckAsync();
    }*/

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        Context.Teardown();
    }

    private static TestServerContext InitializeContext()
    {
        var ctx = new TestServerContext();

        ctx.Initialize(c => { c.SolutionRelativePath = "SmartHome.BlockCode.AspNetCore.Integration.Tests"; });

        return ctx;
    }
}