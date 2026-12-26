using AwesomeAssertions;
using SmartHome.BlockCode.Types.Converters.Default;
using SmartHome.BlockCode.Types.Converters.Exceptions;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Unit.Tests.Converters.Default;

public class BlockCodeNumberNullableConverterTests
{
    private BlockCodeNumberNullableConverter _converter = null!;

    [SetUp]
    public void Setup()
    {
        _converter = new BlockCodeNumberNullableConverter();
    }

    [TestCaseSource(nameof(ToDeserializeValidTestCases))]
    public void When_Deserialize_With_ValidValues_Result_ExpectedValue(string src, BlockCodeNumber? expected)
    {
        // ARRANGE

        // ACT
        var res = _converter.DeserializeVal(src, null);

        // ASSERT
        res.Should().Be(expected);
    }

    private static IEnumerable<TestCaseData> ToDeserializeValidTestCases()
    {
        yield return Create("1", 1d);
        yield return Create("1,2,3", new double?[] { 1, 2, 3 });
        yield return Create("1,n,2", new double?[] { 1, null, 2 });
        yield return Create("n", BlockCodeNumber.Default);
        yield return Create("N", BlockCodeNumber.Default);
        yield return Create("n,n", new double?[] { null, null });
        yield return Create("1,N,2", new double?[] { 1, null, 2 });
        yield return Create("  1 , 2 ", new double?[] { 1, 2 });
        yield return Create("", Array.Empty<double?>());
        yield return Create("   ", Array.Empty<double?>());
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
    public void When_Deserialize_With_DecimalUnderRussianCulture_Result_ExpectedNumber(string src, double expected)
    {
        // ARRANGE

        // ACT
        var res = _converter.DeserializeVal(src, null);

        // ASSERT
        res.Should().Be(new BlockCodeNumber(expected));
    }

    [TestCaseSource(nameof(InvalidValues))]
    public void When_Deserialize_With_InvalidValues_Result_ConverterException(string? src)
    {
        // ARRANGE

        // ACT
        var act = () => _converter.DeserializeVal(src!, null);

        // ASSERT
        act.Should().ThrowExactly<BlockCodeConverterException<BlockCodeNumber>>();
    }

    private static IEnumerable<string?> InvalidValues()
    {
        yield return null;
        yield return "abc";
        yield return "1,abc";
        yield return "1,,2";
        yield return "1,";
        yield return "1.2.3";
    }

    [TestCaseSource(nameof(ToSerializeValidTestCases))]
    public void When_Serialize_With_ValidValue_Result_ExpectedString(BlockCodeNumber src, string expected)
    {
        // ARRANGE

        // ACT
        var val = _converter.Serialize(src, null);

        // ASSERT
        val.Should().Be(expected);
    }

    private static IEnumerable<TestCaseData> ToSerializeValidTestCases()
    {
        yield return Create(BlockCodeNumber.Default, "n");
        yield return Create(Array.Empty<double?>(), "");
        yield return Create(1d, "1");
        yield return Create(1.5d, "1.5");
        yield return Create(-2.25d, "-2.25");
        yield return Create(new double?[] { 1, null, -2.5 }, "1,n,-2.5");
        yield return Create(new double?[] { null, null }, "n,n");
        yield break;

        TestCaseData Create(BlockCodeNumber val, string expected)
        {
            return new TestCaseData(val, expected)
                .SetArgDisplayNames($"To convert: '{val.GetValue}'; Expected: '{expected}'");
        }
    }

    [TestCaseSource(nameof(CompareValues))]
    public void When_Serialize_With_NumberAndNullableConverters_Result_Equal(BlockCodeNumber src)
    {
        // ARRANGE
        var baseConverter = new BlockCodeNumberConverter();

        // ACT
        var nullableResult = _converter.Serialize(src, null);
        var baseResult = baseConverter.Serialize(src, null);

        // ASSERT
        nullableResult.Should().Be(baseResult);
    }

    private static IEnumerable<BlockCodeNumber> CompareValues()
    {
        yield return BlockCodeNumber.Default;
        yield return Array.Empty<double?>();
        yield return 1d;
        yield return 1.5d;
        yield return -2.25d;
        yield return new double?[] { 1, null, -2.5 };
        yield return new double?[] { null, null };
    }

    [Test]
    public void When_Serialize_With_NullValue_Result_Null()
    {
        // ARRANGE
        BlockCodeNumber? src = null;

        // ACT
        var result = _converter.Serialize(src, null);

        // ASSERT
        result.Should().BeNull();
    }
}
