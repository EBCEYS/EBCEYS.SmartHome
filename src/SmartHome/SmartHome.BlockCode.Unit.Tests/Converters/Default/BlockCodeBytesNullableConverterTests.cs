using AwesomeAssertions;
using SmartHome.BlockCode.Types.Converters.Default;
using SmartHome.BlockCode.Types.Converters.Exceptions;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Unit.Tests.Converters.Default;

public class BlockBytesNullableConverterTests
{
    private BlockCodeBytesConverter _converter = null!;

    [SetUp]
    public void Setup()
    {
        _converter = new BlockCodeBytesConverter();
    }

    [TestCaseSource(nameof(ToDeserializeValidTestCases))]
    public void When_Deserialize_With_SpecifiedValidValues_Expect_SpecifiedResult(string src, BlockCodeBytes? expected)
    {
        // ACT:
        var res = _converter.DeserializeVal(src,
            null); // forward null as ValuePropertyInfo, because default converters ignore them now.

        // ASSERT:
        res.Should().Be(expected);
    }

    private static IEnumerable<TestCaseData> ToDeserializeValidTestCases()
    {
        yield return Create("n", new BlockCodeBytes());
        yield return Create("",  new BlockCodeBytes(Array.Empty<byte>()));
        yield return Create("     ", new BlockCodeBytes([]));
        yield return Create("00", new BlockCodeBytes(new byte[] { 0x00 }));
        yield return Create("6e", new BlockCodeBytes(new byte[] { 0x6E }));
        yield return Create("6E", new BlockCodeBytes(new byte[] { 0x6E }));
        yield return Create("DEADBEEF",
            new BlockCodeBytes(new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }));
        yield return Create("  deadbeef  ",
            new BlockCodeBytes(new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }));
        yield return Create("  0A0b  ",
            new BlockCodeBytes(new byte[] { 0x0A, 0x0B }));

        yield break;

        TestCaseData Create(string? toConvert, BlockCodeBytes? expected)
        {
            return new TestCaseData<string?, BlockCodeBytes?>(toConvert, expected)
                .SetArgDisplayNames($"Source: {toConvert ?? "NULL"}. Expected result: {expected?.GetValue ?? "NULL"}");
        }
    }

    [TestCaseSource(nameof(ToDeserializeInvalidTestCases))]
    public void When_Deserialize_With_SpecifiedInvalidSource_Result_ConverterException(string? src)
    {
        // ACT:
#pragma warning disable CS8604 // Possible null reference argument.
        var act = () => _converter.DeserializeVal(src, null);
#pragma warning restore CS8604 // Possible null reference argument.

        // ASSERT:
        act.Should().ThrowExactly<BlockCodeConverterException<BlockCodeBytes>>();
    }

    private static IEnumerable<TestCaseData> ToDeserializeInvalidTestCases()
    {
        yield return Create(null);
        yield return Create("N");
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
    public void When_Serialize_With_SpecifiedCase_Result_ShouldBeExpected(BlockCodeBytes src, string expected)
    {
        // ACT:
        var val = _converter.Serialize(src, null);

        // ASSERT:
        val.Should().BeEquivalentTo(expected);
    }

    [TestCaseSource(nameof(ToConvertersCompareTestCases))]
    public void When_Convert_With_BitAndNullableConvertersWithSpecifiedCase_Result_Equal(BlockCodeBytes src)
    {
        // ARRANGE:
        var baseConverter = new BlockCodeBytesNullableConverter();

        // ACT:
        var nullableResult = _converter.Serialize(src, null);
        var baseResult = baseConverter.Serialize(src, null);

        // ASSERT:
        nullableResult.Should().Be(baseResult);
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
        yield return new BlockCodeBytes(Array.Empty<byte>());
        yield return new BlockCodeBytes(new byte[] { 0x00 });
        yield return new BlockCodeBytes(new byte[] { 0x0A, 0xFF });
        yield return new BlockCodeBytes(new byte[] { 0xDE, 0xAD, 0xBE, 0xEF });
    }
}
