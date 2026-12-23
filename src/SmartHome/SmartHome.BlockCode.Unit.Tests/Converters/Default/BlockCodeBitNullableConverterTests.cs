using AwesomeAssertions;
using SmartHome.BlockCode.Types.Converters.Default;
using SmartHome.BlockCode.Types.Converters.Exceptions;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Unit.Tests.Converters.Default;

public class BlockCodeBitNullableConverterTests
{
    private BlockCodeBitNullableConverter _converter = null!;

    [SetUp]
    public void Setup()
    {
        _converter = new BlockCodeBitNullableConverter();
    }

    [TestCaseSource(nameof(ToDeserializeValidTestCases))]
    public void When_Deserialize_With_SpecifiedValidValues_Expect_SpecifiedResult(string src, BlockCodeBit? expected)
    {
        // ACT:
        var res = _converter.DeserializeVal(src,
            null); // forward null as ValuePropertyInfo, because default converters ignore them now.

        // ASSERT:
        res.Should().Be(expected);
    }

    private static IEnumerable<TestCaseData> ToDeserializeValidTestCases()
    {
        yield return Create("n", new BlockCodeBit());
        yield return Create("1", 1);
        yield return Create("", new BlockCodeBit([]));
        yield return Create("     ", new BlockCodeBit([]));
        yield return Create("1,2,3", new BlockCodeBit(1, 2, 3));
        yield return Create("    1    ,     2    ,    3       ", new BlockCodeBit(1, 2, 3));
        yield return Create("1,n,3", new BlockCodeBit(1, null, 3));
        yield return Create("n,n,n", new BlockCodeBit(null, null, null));
        yield return Create("       n,       n,      n        ", new BlockCodeBit(null, null, null));

        yield break;

        TestCaseData Create(string? toConvert, BlockCodeBit? expected)
        {
            return new TestCaseData<string?, BlockCodeBit?>(toConvert, expected)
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
        act.Should().ThrowExactly<BlockCodeConverterException<BlockCodeBit>>();
    }

    private static IEnumerable<TestCaseData> ToDeserializeInvalidTestCases()
    {
        yield return Create(null);
        yield return Create("ABCCDF");
        yield return Create("1234,abcdef");
        yield break;

        TestCaseData Create(string? toConvert)
        {
            return new TestCaseData<string?>(toConvert)
                .SetArgDisplayNames($"Source: {toConvert ?? "NULL"}");
        }
    }

    [TestCaseSource(nameof(ToSerializeValueTestCases))]
    public void When_Serialize_With_SpecifiedCase_Result_ShouldBeExpected(BlockCodeBit src, string expected)
    {
        // ACT:
        var val = _converter.Serialize(src, null);

        // ASSERT:
        val.Should().BeEquivalentTo(expected);
    }
    

    [TestCaseSource(nameof(ToSerializeInvalidTestCases))]
    public void When_Serialize_With_Result_Nullable_Converter_ShouldBeExpected(BlockCodeBit src)
    {
        //ARRANGE
        var baseConverter = new BlockCodeBitConverter();
        
        // ACT:
        var nullableResult = _converter.Serialize(src, null);
        var baseResult = baseConverter.Serialize(src, null);

       //ASSERT
       nullableResult.Should().Be(baseResult);
    }

    private static IEnumerable<TestCaseData> ToSerializeValueTestCases()
    {
        yield return Create(1);
        yield return Create(new BlockCodeBit());
        yield return Create(new BlockCodeBit(123, 456, 789));
        yield return Create(new BlockCodeBit(123, null, 789));
        yield return Create(new BlockCodeBit(null, null, null));
        yield break;

        TestCaseData Create(BlockCodeBit val)
        {
            return new TestCaseData<BlockCodeBit, string>(val, val.GetValue).SetArgDisplayNames(
                $"To convert: '{val}';, Expected: {val.GetValue}");
        }
    }

    private static IEnumerable<TestCaseData> ToSerializeInvalidTestCases()
    {
        yield return Create(1);
        yield return Create(new BlockCodeBit());
        yield return Create(new BlockCodeBit(123, 456, 789));
        yield return Create(new BlockCodeBit(123, null, 789));
        yield return Create(new BlockCodeBit(null, null, null));
        yield break;

        TestCaseData Create(BlockCodeBit val)
        {
            return new TestCaseData<BlockCodeBit, string>(val, val.GetValue).SetArgDisplayNames(
                $"To convert: '{val}';, Expected: {val.GetValue}");
        }
    }
}