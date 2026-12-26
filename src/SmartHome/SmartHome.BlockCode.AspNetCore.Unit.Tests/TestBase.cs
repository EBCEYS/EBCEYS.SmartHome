using System.Collections;
using Docker.DotNet.Models;
using Ebceys.Tests.Infrastructure.Helpers;
using Ebceys.Tests.Infrastructure.Helpers.TestCaseSources;
using JetBrains.Annotations;

namespace SmartHome.BlockCode.AspNetCore.Unit.Tests;

public abstract class TestBase
{
    protected EbRandomizer Randomizer { get; } = EbRandomizer.Create();
    protected IBlockCodeSerializer DefaultSerializer => BlockCodeSerializer.Instance;
}


[AttributeUsage(AttributeTargets.Method)]
public sealed class TestCaseSourceAttribute<T>() : TestCaseSourceAttribute(typeof(T)) where T : IEnumerable;

[UsedImplicitly, PublicAPI]
public class SerializersTestCaseSource : IEnumerable
{
    public IEnumerator GetEnumerator()
    {
        foreach (var (opts, name) in GetOptions())
        {
            yield return new TestCaseData<BlockCodeSerializer>(new BlockCodeSerializer(opts))
                .SetArgDisplayNames(name);
        }
    }

    public static IEnumerable<(BlockCodeSerializerOptions Opts, string Name)> GetOptions()
    {
        yield return Create(new BlockCodeSerializerOptions(), "Default");
        yield return Create(new BlockCodeSerializerOptions
        {
            Case = EBlockCodeCase.Lower
        }, "Case: lower");
        /*yield return Create(new BlockCodeSerializerOptions()
        {
            Case = EBlockCodeCase.Upper
        }, "Case: upper");*/ // TODO: fix serializer with UPPER and LOWER case settings
        yield return Create(new BlockCodeSerializerOptions
        {
            Case = EBlockCodeCase.Original
        }, "Case: original");
        yield return Create(new BlockCodeSerializerOptions
        {
            WriteIntended = true
        }, "WriteIntended: true");
        yield return Create(new BlockCodeSerializerOptions
        {
            WriteIntended = false
        }, "WriteIntended: false");
        
        yield break;

        (BlockCodeSerializerOptions Opts, string Name) Create(BlockCodeSerializerOptions opt, string name)
        {
            return (opt, name);
        }
    }
}