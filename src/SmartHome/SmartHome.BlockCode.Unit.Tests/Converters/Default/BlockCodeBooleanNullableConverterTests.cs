using AwesomeAssertions;
using SmartHome.BlockCode.Types.Converters.Default;
using SmartHome.BlockCode.Types.Converters.Exceptions;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Unit.Tests.Converters.Default;

public class BlockCodeBooleanNullableConverterTests
{
    private BlockCodeBooleanNullableConverter _converter = null!;

    [SetUp]
    public void Setup()
    {
        _converter = new BlockCodeBooleanNullableConverter();
    }

    [TestCaseSource(nameof(ToSerializeValidTestCases))]
    public void When_Serialize_With_ValidValue_Result_ExpectedString(BlockCodeBoolean src, string expected)
    {
        // ARRANGE

        // ACT
        var val = _converter.Serialize(src, null);

        // ASSERT
        val.Should().Be(expected);
    }
    
    [TestCaseSource(nameof(ToDeserializeValidTestCases))]
    public void When_Deserialize_With_ValidValues_Result_ExpectedValue(string src, BlockCodeBoolean? expected)
    {
        // ARRANGE

        // ACT
        var res = _converter.DeserializeVal(src, null);

        // ASSERT
        res.Should().Be(expected);
    }

    [TestCaseSource(nameof(InvalidValues))]
    public void When_Deserialize_With_InvalidValues_Result_ConverterException(string? src)
    {
        // ARRANGE

        // ACT
        var act =()=> _converter.DeserializeVal(src!, null);

        // ASSERT
        act.Should().ThrowExactly<BlockCodeConverterException<BlockCodeBoolean>>();        
    }

    [TestCaseSource(nameof(CompareValues))]
    public void When_Serialize_With_BooleanAndNullableConverters_Result_Equal(BlockCodeBoolean src)
    {
        // ARRANGE
        var baseConverter = new BlockCodeBooleanConverter();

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
        BlockCodeBoolean? src = null;

        // ACT
        var res = _converter.Serialize(src, null);

        // ASSERT
        res.Should().BeNull();
    }

    private static IEnumerable<BlockCodeBoolean> CompareValues()
    {
        yield return BlockCodeBoolean.Default;
        yield return new BlockCodeBoolean(false);
        yield return new BlockCodeBoolean(true);
        yield return new BlockCodeBoolean(new bool?[] { true, false, null });
        yield return new BlockCodeBoolean(Array.Empty<bool>());
        yield return new BlockCodeBoolean(new bool?[]{null, null});
    }
    private static IEnumerable<string?> InvalidValues()
    {
        yield return null;
        yield return "x";
        yield return "tx";
       yield return "t,,f";
        yield return "t,";
        yield return ", ";
        yield return "trash";
       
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
    
    private static IEnumerable<TestCaseData> ToDeserializeValidTestCases()
    {
        yield return new TestCaseData("t", new BlockCodeBoolean(true));
        yield return new TestCaseData("f", new BlockCodeBoolean(false));
        yield return new TestCaseData("n", BlockCodeBoolean.Default);
        yield return new TestCaseData("N", BlockCodeBoolean.Default);
        yield return new TestCaseData("T,F", new BlockCodeBoolean(new bool?[] { true, false }));
        yield return new TestCaseData("t,f",new BlockCodeBoolean(new bool?[] { true, false }));
        yield return new TestCaseData("t,f,n", new BlockCodeBoolean(new bool?[] { true, false, null }));
        yield return new TestCaseData("t,f,N", new BlockCodeBoolean(new bool?[] { true, false, null }));
        yield return new TestCaseData("n,n", new BlockCodeBoolean(new bool?[] { null, null }));
        yield return new TestCaseData("t ,f ,n  ", new BlockCodeBoolean(new bool?[] { true, false, null }));
        yield return new TestCaseData(" ", new BlockCodeBoolean(Array.Empty<bool>()));
        yield return new TestCaseData("", new BlockCodeBoolean(Array.Empty<bool>()));
    }
}
