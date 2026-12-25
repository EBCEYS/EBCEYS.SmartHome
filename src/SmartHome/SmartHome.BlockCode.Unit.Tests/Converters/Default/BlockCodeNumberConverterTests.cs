using AwesomeAssertions;
using SmartHome.BlockCode.Types.Converters.Default;
using SmartHome.BlockCode.Types.Converters.Exceptions;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Unit.Tests.Converters.Default;

public class BlockCodeNumberConverterTests
{
    private BlockCodeNumberConverter _converter = null!;

    [SetUp]
    public void Setup()
    {
        _converter = new BlockCodeNumberConverter();
    }

    [TestCaseSource(nameof(ToDeserializeValidTestCases))]
    public void When_Deserialize_With_ValidSource_Expect_Result(string src, BlockCodeNumber expected)
    {
        var res = _converter.DeserializeVal(src, null);
        res.Should().Be(expected);
    }

    private static IEnumerable<TestCaseData> ToDeserializeValidTestCases()
    {
        yield return Create("1", new BlockCodeNumber(1d));
        yield return Create("1,2,3", new BlockCodeNumber(new double[] { 1, 2, 3 }));
        yield return Create("1,n,2", new BlockCodeNumber(new double?[] { 1, null, 2 }));
        yield return Create("n", BlockCodeNumber.Default);
        yield return Create("n,n", new BlockCodeNumber(new double?[] { null, null }));
        yield return Create("  1 , 2 ", new BlockCodeNumber(new double[] { 1, 2 }));
        yield return Create("", new BlockCodeNumber(Array.Empty<double>()));
        yield return Create("   ", new BlockCodeNumber(Array.Empty<double>()));
        yield break;

        TestCaseData Create(string src, BlockCodeNumber expected)
        {
            return new TestCaseData(src, expected)
                .SetArgDisplayNames($"Source: '{src}'; Expected: '{expected.GetValue}'");
        }
    }

    [TestCase("1.5", 1.5d)]
    [TestCase("-2.25", -2.25d)]
    [SetCulture("ru-RU")]
    public void When_Deserialize_Decimal_UnderRussianCulture_ExpectNumber(string src, double expected)
    {
        var res = _converter.DeserializeVal(src, null);
        res.Should().Be(new BlockCodeNumber(expected));
    }

    [TestCaseSource(nameof(ToDeserializeInvalidTestCases))]
    public void When_Deserialize_With_InvalidSource_Result_ConverterException(string? src)
    {
        var act = () => _converter.DeserializeVal(src!, null);
        act.Should().ThrowExactly<BlockCodeConverterException<BlockCodeNumber>>();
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
        yield return "abc";
        yield return "1,abc";
        yield return "1,,2";
        yield return "1,";
        yield return "1.2.3";
        yield return "N";
    }

    [TestCaseSource(nameof(ToSerializeValidTestCases))]
    public void When_Serialize_With_ValidValue_Expect_String(BlockCodeNumber src, string expected)
    {
        var val = _converter.Serialize(src, null);
        val.Should().Be(expected);
    }

    private static IEnumerable<TestCaseData> ToSerializeValidTestCases()
    {
        yield return Create(BlockCodeNumber.Default, "n");
        yield return Create(new BlockCodeNumber(Array.Empty<double>()), "");
        yield return Create(new BlockCodeNumber(1d), "1");
        yield return Create(new BlockCodeNumber(1.5d), "1.5");
        yield return Create(new BlockCodeNumber(-2.25d), "-2.25");
        yield return Create(new BlockCodeNumber(new double?[] { 1, null, -2.5 }), "1,n,-2.5");
        yield return Create(new BlockCodeNumber(new double?[] { null, null }), "n,n");
        yield break;

        TestCaseData Create(BlockCodeNumber val, string expected)
        {
            return new TestCaseData(val, expected)
                .SetArgDisplayNames($"To convert: '{val.GetValue}'; Expected: '{expected}'");
        }
    }
}
