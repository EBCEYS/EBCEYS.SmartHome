using Ebceys.Tests.Infrastructure.Helpers;

namespace SmartHome.BlockCode.Unit.Tests;

public abstract class TestBase
{
    protected EbRandomizer Randomizer { get; } = EbRandomizer.Create();
}