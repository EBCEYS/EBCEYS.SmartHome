using AwesomeAssertions;
using Microsoft.AspNetCore.Mvc;
using SmartHome.BlockCode.AspNetCore.Models;
using SmartHome.BlockCode.Extensions;
using SmartHome.BlockCode.Types.DataBlocks;

namespace SmartHome.BlockCode.AspNetCore.Unit.Tests.Models;

public class BlockCodeProblemDetailsTests : TestBase
{
    [TestCaseSource(nameof(SrcAndExpectedPd))]
    public void When_MethodCast_With_ExistProblemDetails_Result_CastsSuccessfully(ProblemDetails src,
        BlockCodeProblemDetails expected)
    {
        // ACT:
        var casted = BlockCodeProblemDetails.Cast(src);

        var data = BlockCodeSerializer.Instance.SerializeToString(casted);
        var exp = BlockCodeSerializer.Instance.SerializeToString(expected);

        // ASSERT:
        TestContext.WriteLine($"Casted  : {data}");
        TestContext.WriteLine($"Expected: {exp}");
        casted.Should().BeEquivalentTo(expected);
    }

    [TestCaseSource(nameof(SrcAndExpectedPd))]
    public void When_Cast_With_ExistProblemDetails_Result_CastsSuccessfully(ProblemDetails src,
        BlockCodeProblemDetails expected)
    {
        // ACT:
        var casted = (BlockCodeProblemDetails)src;

        var data = BlockCodeSerializer.Instance.SerializeToString(casted);
        var exp = BlockCodeSerializer.Instance.SerializeToString(expected);

        // ASSERT:
        TestContext.WriteLine($"Casted  : {data}");
        TestContext.WriteLine($"Expected: {exp}");
        casted.Should().BeEquivalentTo(expected);
    }

    private static IEnumerable<TestCaseData> SrcAndExpectedPd()
    {
        yield return Create(x =>
        {
            x.Title = "Title";
            return x;
        }, x => x with { Title = "Title" }, "Title");
        yield return Create(x =>
        {
            x.Title = "Title";
            x.Detail = "Detail";
            return x;
        }, x => x with { Title = "Title", Detail = "Detail" }, "Title and Detail");
        yield return Create(x =>
        {
            x.Instance = "Instance";
            return x;
        }, x => x with { Instance = "Instance" }, "Instance");
        yield return Create(x =>
        {
            x.Type = "Type";
            return x;
        }, x => x with { Type = "Type" }, "Type");
        yield return Create(x =>
        {
            x.Status = 1234;
            return x;
        }, x => x with { Status = 1234 }, "Status");
        yield return Create(x =>
        {
            x.Extensions = new Dictionary<string, object?>
            {
                { "key", "value" },
                { "value", "key" }
            };
            return x;
        }, x => x with
        {
            Extensions = new BlockCodeProblemDetailsExtensions
            {
                DataBlockHeaders = new DataBlockHeaders(('k', 'v'), ('v', 'k'))
            }
        }, "Extensions trimmed");

        yield break;

        TestCaseData Create(Func<ProblemDetails, ProblemDetails> modifier,
            Func<BlockCodeProblemDetails, BlockCodeProblemDetails> expected, string msg)
        {
            var src = new ProblemDetails();
            src = modifier(src);
            var targ = new BlockCodeProblemDetails();
            targ = expected(targ);
            return new TestCaseData<ProblemDetails, BlockCodeProblemDetails>(src, targ).SetArgDisplayNames(msg);
        }
    }

    [TestCaseSource<SerializersTestCaseSource>]
    public void When_SerializeAndDeserializeProblemDetails_With_SpecifiedSerializer_Result_Successfully(
        BlockCodeSerializer serializer)
    {
        // ARRANGE:
        var src = new BlockCodeProblemDetails
        {
            Instance = Randomizer.String(10),
            Status = Randomizer.Int(0, ushort.MaxValue),
            Title = Randomizer.String(10),
            Type = Randomizer.String(10),
            Detail = Randomizer.String(10),
            Extensions = new BlockCodeProblemDetailsExtensions
            {
                DataBlockHeaders = RandomHeaders(),
                Data = Randomizer.String(10)
            }
        };

        // ACT:
        var serialized = serializer.SerializeToString(src);
        var deserialized = serializer.Deserialize<BlockCodeProblemDetails>(serialized);

        TestContext.WriteLine($"Serialized: {serialized}");

        // ASSERT:
        src.Should().BeEquivalentTo(deserialized);
    }

    private DataBlockHeaders RandomHeaders()
    {
        const string alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var headers = Randomizer.Array((_, r) => r.RandomElement(alphabet), 5)
            .Select(x => (new DataBlockHeaderKey(x), new DataBlockHeaderValue(x)))
            .DistinctBy(x => x.Item1)
            .ToArray();
        return new DataBlockHeaders(headers);
    }
}