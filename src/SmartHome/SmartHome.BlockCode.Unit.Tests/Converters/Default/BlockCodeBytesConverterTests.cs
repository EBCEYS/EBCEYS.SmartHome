using AwesomeAssertions;
using SmartHome.BlockCode.Types.Converters.Default;
using SmartHome.BlockCode.Types.Converters.Exceptions;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Unit.Tests.Converters.Default;

public class BlockCodeBytesConverterTests
{
    private BlockCodeBytesConverter _converter = null!;

    [SetUp]
    public void Setup()
    {
        _converter = new BlockCodeBytesConverter();
    }

    [TestCaseSource(nameof(ToDeserializeValidTestCases))]
    public void When_Deserialize_With_SpecifiedValidValues_Expect_SpecifiedResult(
        string src, BlockCodeBytes expected)
    {
        // ACT
        var res = _converter.DeserializeVal(src, null);

        // ASSERT
        res.Should().Be(expected);
    }

    private static IEnumerable<TestCaseData> ToDeserializeValidTestCases()
    {
        yield return Create("n", BlockCodeBytes.Default);
        yield return Create("", new BlockCodeBytes(Array.Empty<byte>()));
        yield return Create("    ", new BlockCodeBytes(Array.Empty<byte>()));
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

        TestCaseData Create(string src, BlockCodeBytes expected)
        {
            return new TestCaseData(src, expected)
                .SetArgDisplayNames($"Source: '{src}'; Expected: '{expected.GetValue}'");
        }
    }
    
    [TestCaseSource(nameof(ToDeserializeInvalidTestCases))]
    public void When_Deserialize_With_SpecifiedInvalidSource_Result_ConverterException(string? src)
    {
        // ACT
        var act = () => _converter.DeserializeVal(src!, null);

        // ASSERT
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
        yield break;

        TestCaseData Create(string? toConvert)
        {
            return new TestCaseData(toConvert)
                .SetArgDisplayNames($"Source: {toConvert ?? "NULL"}");
        }
    }

    
    [TestCaseSource(nameof(ToSerializeValueTestCases))]
    public void When_Serialize_With_SpecifiedCase_Result_ShouldBeExpected(
        BlockCodeBytes src, string expected)
    {
        // ACT
        var val = _converter.Serialize(src, null);

        // ASSERT
        val.Should().Be(expected);
    }

    private static IEnumerable<TestCaseData> ToSerializeValueTestCases()
    {
        yield return Create(BlockCodeBytes.Default, "n");
        yield return Create(new BlockCodeBytes(Array.Empty<byte>()), "");
        yield return Create(new BlockCodeBytes(new byte[] { 0x00 }), "00");
        yield return Create(new BlockCodeBytes(new byte[] { 0x0A, 0xFF }), "0AFF");
        yield return Create(new BlockCodeBytes(new byte[] { 0xDE, 0xAD, 0xBE, 0xEF }),
            "DEADBEEF");
        yield break;

        TestCaseData Create(BlockCodeBytes val, string expected)
        {
            return new TestCaseData(val, expected)
                .SetArgDisplayNames($"To convert: '{val.GetValue}'; Expected: '{expected}'");
        }
    }
}