using AwesomeAssertions;
using SmartHome.BlockCode.Types.Converters.Default;
using SmartHome.BlockCode.Types.Converters.Exceptions;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Unit.Tests.Converters.Default;

public class BlockCodeBooleanConverterTests
{
    private BlockCodeBooleanConverter _converter = null!;

    [SetUp]
    public void Setup()
    {
        _converter = new BlockCodeBooleanConverter();
    }

    [TestCaseSource(nameof(ToDeserializeValidTestCases))]
    public void CanDeserializeVal(string src, BlockCodeBoolean expected)
    {
        var res = _converter.DeserializeVal(src, null);
        res.Should().Be(expected);
    }

    [TestCaseSource(nameof(ToDeserializeInvalidTestCases))]
    public void CanDeserializeInvalid(string? src)
    {
        var act = () =>  _converter.DeserializeVal(src!, null);
        act.Should().ThrowExactly<BlockCodeConverterException<BlockCodeBoolean>>();
    }

    [TestCaseSource(nameof(ToSerializeValidTestCases))]
    public void CanSerializeVal(BlockCodeBoolean src, string expected)
    {
        var val = _converter.Serialize(src, null);
        val.Should().Be(expected);
    }

    private static IEnumerable<TestCaseData> ToDeserializeInvalidTestCases()
    {
        foreach (var value in InvalidValues())
        {
            yield return new TestCaseData(value);
        }
    }

   

    private static IEnumerable<string?> InvalidValues()
    {
       yield return null;
       yield return "x";
       yield return "tx";
       yield return "T,F";
       yield return "t,,f";
       yield return "t,";
       yield return ", ";
       yield return "trash";
       
    }

    private static IEnumerable<TestCaseData> ToDeserializeValidTestCases()
    {
        yield return new TestCaseData("t", new BlockCodeBoolean(true));
        yield return new TestCaseData("f", new BlockCodeBoolean(false));
        yield return new TestCaseData("n", BlockCodeBoolean.Default);
        yield return new TestCaseData("t,f",new BlockCodeBoolean(new bool?[] { true, false }));
        yield return new TestCaseData("t,f,n", new BlockCodeBoolean(new bool?[] { true, false, null }));
        yield return new TestCaseData("n,n", new BlockCodeBoolean(new bool?[] { null, null }));
        yield return new TestCaseData("t ,f ,n  ", new BlockCodeBoolean(new bool?[] { true, false, null }));
        yield return new TestCaseData(" ", new BlockCodeBoolean(Array.Empty<bool>()));
        yield return new TestCaseData("", new BlockCodeBoolean(Array.Empty<bool>()));
    }

    private static IEnumerable<TestCaseData> ToSerializeValidTestCases()
    {
        yield return new TestCaseData(BlockCodeBoolean.Default, "n");
        yield return new TestCaseData(new BlockCodeBoolean(false), "f");
        yield return new TestCaseData(new BlockCodeBoolean(true), "t");
        yield return new TestCaseData(new BlockCodeBoolean(new bool?[] { true, false, null }),"t,f,n");
        yield return new TestCaseData(new BlockCodeBoolean(Array.Empty<bool>()), "");
        yield return new TestCaseData(new BlockCodeBoolean(new bool?[]{null, null}), "n,n");
    }
}