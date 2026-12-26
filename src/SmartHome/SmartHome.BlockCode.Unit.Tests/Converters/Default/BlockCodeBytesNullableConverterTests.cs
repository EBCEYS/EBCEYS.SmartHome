using AwesomeAssertions;
using SmartHome.BlockCode.Types.Converters.Default;
using SmartHome.BlockCode.Types.Converters.Exceptions;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Unit.Tests.Converters.Default;

public class BlockCodeBytesNullableConverterTests
{
    private BlockCodeBytesNullableConverter _converter = null!;

    [SetUp]
    public void Setup()
    {
        _converter = new BlockCodeBytesNullableConverter();
    }

    [TestCaseSource(nameof(ToDeserializeValidTestCases))]
    public void When_Deserialize_With_ValidValues_Result_ExpectedValue(string src, BlockCodeBytes? expected)
    {
        // ARRANGE

        // ACT
        var res = _converter.DeserializeVal(src,
            null); // forward null as ValuePropertyInfo, because default converters ignore them now.

        // ASSERT
        res.Should().Be(expected);
    }

    private static IEnumerable<TestCaseData> ToDeserializeValidTestCases()
    {
        yield return Create("n", BlockCodeBytes.Default);
        yield return Create("N", BlockCodeBytes.Default);
        yield return Create("",  Array.Empty<byte>());
        yield return Create("     ", Array.Empty<byte>());
        yield return Create("00", new byte[] { 0x00 });
        yield return Create("6e", new byte[] { 0x6E });
        yield return Create("6E", new byte[] { 0x6E });
        yield return Create("DEADBEEF",
            new byte[] { 0xDE, 0xAD, 0xBE, 0xEF });
        yield return Create("  deadbeef  ",
           new byte[] { 0xDE, 0xAD, 0xBE, 0xEF });
        yield return Create("  0A0b  ",
            new byte[] { 0x0A, 0x0B });

        yield break;

        TestCaseData Create(string? toConvert, BlockCodeBytes? expected)
        {
            return new TestCaseData<string?, BlockCodeBytes?>(toConvert, expected)
                .SetArgDisplayNames($"Source: {toConvert ?? "NULL"}. Expected result: {expected?.GetValue ?? "NULL"}");
        }
    }

    [TestCaseSource(nameof(ToDeserializeInvalidTestCases))]
    public void When_Deserialize_With_InvalidValues_Result_ConverterException(string? src)
    {
        // ARRANGE

        // ACT
#pragma warning disable CS8604 // Possible null reference argument.
        var act = () => _converter.DeserializeVal(src, null);
#pragma warning restore CS8604 // Possible null reference argument.

        // ASSERT
        act.Should().ThrowExactly<BlockCodeConverterException<BlockCodeBytes>>();
    }

    private static IEnumerable<TestCaseData> ToDeserializeInvalidTestCases()
    {
        yield return Create(null);
        yield return Create("ABC");
        yield return Create("GG");
        yield return Create("0x0A");
        yield return Create("DE AD");
        yield return Create("1234,abcdef");
        yield break;

        TestCaseData Create(string? toConvert)
        {
            return new TestCaseData<string?>(toConvert)
                .SetArgDisplayNames($"Source: {toConvert ?? "NULL"}");
        }
    }

    [TestCaseSource(nameof(ToSerializeValueTestCases))]
    public void When_Serialize_With_ValidValue_Result_ExpectedString(BlockCodeBytes src, string expected)
    {
        // ARRANGE

        // ACT
        var val = _converter.Serialize(src, null);

        // ASSERT
        val.Should().BeEquivalentTo(expected);
    }

    [TestCaseSource(nameof(ToConvertersCompareTestCases))]
    public void When_Serialize_With_BytesAndNullableConverters_Result_Equal(BlockCodeBytes src)
    {
        // ARRANGE
        var baseConverter = new BlockCodeBytesConverter();

        // ACT
        var nullableResult = _converter.Serialize(src, null);
        var baseResult = baseConverter.Serialize(src, null);

        // ASSERT
        nullableResult.Should().Be(baseResult);
    }
    [Test]
    public void When_Serialize_With_NullValue_Result_Null()
    {
        // ARRANGE
        BlockCodeBytes? src = null;

        // ACT
        var res = _converter.Serialize(src, null);

        // ASSERT
        res.Should().BeNull();
    }

    private static IEnumerable<TestCaseData> ToSerializeValueTestCases()
    {
        foreach (var val in SerializeValues())
        {
            yield return new TestCaseData<BlockCodeBytes, string>(val, val.GetValue)
                .SetArgDisplayNames($"To convert: '{val}';, Expected: {val.GetValue}");
        }
    }

    private static IEnumerable<TestCaseData> ToConvertersCompareTestCases()
    {
        foreach (var val in SerializeValues())
        {
            yield return new TestCaseData<BlockCodeBytes>(val)
                .SetArgDisplayNames($"To convert: '{val}';, Value: {val.GetValue}");
        }
    }

    private static IEnumerable<BlockCodeBytes> SerializeValues()
    {
        yield return BlockCodeBytes.Default;
        yield return Array.Empty<byte>();
        yield return new byte[] { 0x00 };
        yield return new byte[] { 0x0A, 0xFF };
        yield return new byte[] { 0xDE, 0xAD, 0xBE, 0xEF };
    }
}
