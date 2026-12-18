using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using AwesomeAssertions;
using ICSharpCode.SharpZipLib.GZip;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Exception;
using SmartHome.BlockCode.Extensions;
using SmartHome.BlockCode.Parsing;
using SmartHome.BlockCode.Types;
using SmartHome.BlockCode.Types.Converters;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Unit.Tests.Serialization;

public class BlockCodeSerializerTests : TestBase
{
    private IBlockCodeSerializer _serializerDefault = null!;
    private BlockCodeSerializer _serializerIndendent = null!;

    [SetUp]
    public void Setup()
    {
        _serializerIndendent = new BlockCodeSerializer(new BlockCodeSerializerOptions
        {
            WriteIntended = true
        });
        _serializerDefault = BlockCodeSerializer.Instance;
    }

    private const string DefaultExpected = """Number=3214;Some=31241;Bit=1;NumberNullable=3214;SNnv=3212131;String="some";Boolean=t,f,t,f;[TestData];Number=n;[TestDataNullable T=D];Number=1;[TD T=D a=b c=d];Number=12341.123,1239104.1;NumberNullable=1;""";

    private const string WriteIntendedExpected = "Number=3214;\nSome=31241;\nBit=1;\nNumberNullable=3214;\nSNnv=3212131;\nString=\"some\";\nBoolean=t,f,t,f;\n[TestData];\nNumber=n;\n[TestDataNullable T=D];\nNumber=1;\n[TD T=D a=b c=d];\nNumber=12341.123,1239104.1;\nNumberNullable=1;\n";

    [Test]
    public void When_SerializeToString_With_DefaultTestDto_Result_Serialized()
    {
        // ARRANGE:
        var src = CreateTestDto();

        // ACT:
        var str = _serializerIndendent.SerializeToString(src);
        TestContext.WriteLine("Serialized:\n" + str);
        var des = _serializerIndendent.Deserialize<TestDto>(str);
        TestContext.WriteLine("Deserialized:\n" + _serializerIndendent.SerializeToString(des!));

        // ASSERT:
        des.Should().NotBeNull();
        des.Should().BeEquivalentTo(src);
    }

    [Test]
    public void When_SerializeToString_With_DefaultTestDtoAndDefaultSerializer_Result_Serialized()
    {
        // ARRANGE:
        var src = CreateTestDto();

        // ACT:
        var str = _serializerDefault.SerializeToString(src);
        TestContext.WriteLine("Serialized:\n" + str);
        var des = _serializerDefault.Deserialize<TestDto>(str);
        TestContext.WriteLine("Deserialized:\n" + _serializerDefault.SerializeToString(des!));

        // ASSERT:
        des.Should().NotBeNull();
        des.Should().BeEquivalentTo(src);
    }

    [Test]
    public void SameObjectSerialization_Json_CheckResSize()
    {
        // ARRANGE:
        var jsonSettings = new JsonSerializerOptions
        {
            WriteIndented = false,
            IncludeFields = false,
            IgnoreReadOnlyFields = true,
            IgnoreReadOnlyProperties = false,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters =
            {
                new BlockCodePropsConverter<BlockCodeBit>(),
                new BlockCodePropsConverter<BlockCodeBoolean>(),
                new BlockCodePropsConverter<BlockCodeNumber>(),
                new BlockCodePropsConverter<BlockCodeString>()
            }
        };
        const int repeats = 100_000;
        const int chunkSize = 64;
        var src = CreateTestDto();

        // ACT:
        var jsonBytesUtf8 = JsonSerializer.SerializeToUtf8Bytes(src);
        var jsonBytesAscii = BlockCodeCulture.Encoding.GetBytes(JsonSerializer.Serialize(src, jsonSettings));
        var blockCodeBytes = _serializerDefault.SerializeToBytes(src);

        const int level = 6;
        var gziped1 = GZipBytes(jsonBytesUtf8);
        var gziped2 = GZipBytes(jsonBytesAscii);
        var gziped3 = GZipBytes(blockCodeBytes);

        _ = CheckTime(() => JsonSerializer.Serialize(jsonBytesUtf8), 10).ToArray();
        _ = CheckTime(() => JsonSerializer.Serialize(jsonBytesUtf8, jsonSettings), 10).ToArray();
        _ = CheckTime(() => _serializerDefault.SerializeToString(src), 10).ToArray();


        var jsonBytesTimes = CheckTime(() => JsonSerializer.Serialize(jsonBytesUtf8), repeats).ToArray();
        var jsonBytesSlimTimes =
            CheckTime(() => JsonSerializer.Serialize(jsonBytesUtf8, jsonSettings), repeats).ToArray();
        var blockCodeTimes = CheckTime(() => _serializerDefault.SerializeToString(src), repeats).ToArray();

        // ASSERT:
        TestContext.WriteLine(
            $"Json default: {jsonBytesUtf8.Length} bytes (gziped({level}): {gziped1.Length})\n{Encoding.ASCII.GetString(jsonBytesUtf8)}\n");
        TestContext.WriteLine(
            $"Json slim: {jsonBytesAscii.Length} bytes (gziped({level}): {gziped2.Length})\n{Encoding.ASCII.GetString(jsonBytesAscii)}\n");
        TestContext.WriteLine(
            $"BlockCode: {blockCodeBytes.Length} bytes (gziped({level}): {gziped3.Length})\n{Encoding.ASCII.GetString(blockCodeBytes)}\n");

        WriteStats(jsonBytesTimes, "json");
        WriteStats(jsonBytesSlimTimes, "json-slim");
        WriteStats(blockCodeTimes, "block-code");

        return;

        IEnumerable<(TimeSpan, int)> CheckTime(Action act, int repeates)
        {
            foreach (var iter in Enumerable.Range(0, repeates))
            {
                var sw = Stopwatch.StartNew();
                for (var i = 0; i < chunkSize; i++)
                {
                    act();
                }

                sw.Stop();
                yield return (sw.Elapsed, iter);
            }
        }

        void WriteStats((TimeSpan, int)[] times, string desc)
        {
            var max = times.MaxBy(x => x.Item1);
            var min = times.MinBy(x => x.Item1);
            var med = times.Sum(x => x.Item1.TotalMilliseconds) / times.Length;
            var median = times[times.Length / 2].Item1;

            var numOfGreater = Convert.ToDouble(times.Count(x => x.Item1.TotalMilliseconds >= med));
            var numOfLess = Convert.ToDouble(times.Count(x => x.Item1.TotalMilliseconds < med));

            TestContext.WriteLine();
            TestContext.WriteLine("------------------");
            TestContext.WriteLine($"Results for {desc} with {times.Length} num of actions (chunk size {chunkSize}):");
            TestContext.WriteLine($" * max - {max.Item1.TotalMilliseconds}ms on iteration #{max.Item2}");
            TestContext.WriteLine($" * min - {min.Item1.TotalMilliseconds}ms on iteration #{min.Item2}");
            TestContext.WriteLine($" * med - {med}ms");
            TestContext.WriteLine($" * median - {median.TotalMilliseconds}ms");
            TestContext.WriteLine(
                $" * num of elements greater then med - {numOfGreater} ({numOfGreater / Convert.ToDouble(times.Length) * 100.0}%)");
            TestContext.WriteLine(
                $" * num of elements lesser then med - {numOfLess} ({numOfLess / Convert.ToDouble(times.Length) * 100.0}%)");
            TestContext.WriteLine("------------------");
            TestContext.WriteLine();
        }

        byte[] GZipBytes(byte[] source, int level = 6)
        {
            using var ms = new MemoryStream(source);
            ms.Seek(0, SeekOrigin.Begin);
            using var target = new MemoryStream();
            GZip.Compress(ms, target, true, level: level);

            return target.ToArray();
        }
    }

    [Test]
    public void When_SerializeToString_With_DefaultOptions_Result_MatchesExpectedFormat()
    {
        // ARRANGE:
        var src = CreateTestDto();

        // ACT:
        var actual = _serializerDefault.SerializeToString(src);

        // ASSERT:
        actual.Should().Be(DefaultExpected);
    }

    [Test]
    public void When_SerializeToString_With_WriteIntended_Result_MatchesExpectedFormat()
    {
        // ARRANGE:
        var src = CreateTestDto();

        // ACT:
        var actual = _serializerIndendent.SerializeToString(src);

        // ASSERT:
        actual.Should().Be(WriteIntendedExpected);
    }

    [TestCase(EBlockCodeCase.Lower)]
    [TestCase(EBlockCodeCase.Upper)]
    public void When_SerializeToString_With_Case_Result_MatchesExpectedFormat(EBlockCodeCase @case)
    {
        // ARRANGE:
        var serializer = new BlockCodeSerializer(new BlockCodeSerializerOptions
        {
            Case = @case
        });
        var src = CreateTestDto();

        // ACT:
        var actual = serializer.SerializeToString(src);

        // ASSERT:
        var expected = @case == EBlockCodeCase.Lower
            ? DefaultExpected.ToLowerInvariant()
            : DefaultExpected.ToUpperInvariant();

        actual.Should().Be(expected);
    }

    [TestCase(EBlockCodeCase.Lower)]
    [TestCase(EBlockCodeCase.Upper)]
    public void When_SerializeToString_With_WriteIntended_And_Case_Result_MatchesExpectedFormat(EBlockCodeCase @case)
    {
        // ARRANGE:
        var serializer = new BlockCodeSerializer(new BlockCodeSerializerOptions
        {
            Case = @case,
            WriteIntended = true
        });
        var src = CreateTestDto();

        // ACT:
        var actual = serializer.SerializeToString(src);

        // ASSERT:
        var expected = @case == EBlockCodeCase.Lower
            ? WriteIntendedExpected.ToLowerInvariant()
            : WriteIntendedExpected.ToUpperInvariant();

        actual.Should().Be(expected);
    }

    [Test]
    public void When_SerializeToString_With_EmptyDto_And_DefaultOptions_Throws()
    {
        // ARRANGE:
        var serializer = new BlockCodeSerializer();
        var src = new NoPropertiesDto();

        // ACT:
        Action act = () => serializer.SerializeToString(src);

        // ASSERT:
        act.Should().Throw<BlockCodeSerializerException>();
    }

    [Test]
    public void When_SerializeToString_With_OnlyPlainPropertiesDto_And_DefaultOptions_Throws()
    {
        // ARRANGE:
        var serializer = new BlockCodeSerializer();
        var src = new OnlyPlainPropertiesDto();

        // ACT:
        Action act = () => serializer.SerializeToString(src);

        // ASSERT:
        act.Should().Throw<BlockCodeSerializerException>();
    }

    [TestCase(EBlockCodeValidationCrit.Warning)]
    [TestCase(EBlockCodeValidationCrit.Critical)]
    public void When_SerializeToString_With_EmptyDto_And_DisabledNormalValidation_ReturnsEmptyString(
        EBlockCodeValidationCrit criticality)
    {
        // ARRANGE:
        var serializer = new BlockCodeSerializer(new BlockCodeSerializerOptions
        {
            MaxValidationCriticality = criticality
        });
        var src = new NoPropertiesDto();

        // ACT:
        var actual = serializer.SerializeToString(src);

        // ASSERT:
        actual.Should().BeEmpty();
    }

    [TestCase(EBlockCodeValidationCrit.Warning)]
    [TestCase(EBlockCodeValidationCrit.Critical)]
    public void When_SerializeToString_With_OnlyPlainPropertiesDto_And_DisabledNormalValidation_ReturnsEmptyString(
        EBlockCodeValidationCrit criticality)
    {
        // ARRANGE:
        var serializer = new BlockCodeSerializer(new BlockCodeSerializerOptions
        {
            MaxValidationCriticality = criticality
        });
        var src = new OnlyPlainPropertiesDto();

        // ACT:
        var actual = serializer.SerializeToString(src);

        // ASSERT:
        actual.Should().BeEmpty();
    }

    [TestCase(EBlockCodeValidationCrit.Warning)]
    [TestCase(EBlockCodeValidationCrit.Critical)]
    [TestCase(EBlockCodeValidationCrit.Normal)]
    public void When_SerializeToString_With_DtoWithNestedData_And_AnyValidationCriticality_Throws(
        EBlockCodeValidationCrit criticality)
    {
        // ARRANGE:
        var serializer = new BlockCodeSerializer(new BlockCodeSerializerOptions
        {
            MaxValidationCriticality = criticality
        });
        var src = new DtoWithNestedData();

        // ACT:
        Action actual = () => serializer.SerializeToString(src);

        // ASSERT:
        actual.Should().Throw<BlockCodeSerializerException>();
    }

    private static TestDto CreateTestDto()
    {
        var src = new TestDto
        {
            TestDataNamed = new TestDataDto
            {
                DataType = EBlockCodeDataType.D,
                AdditionalHeaders = new DataBlockHeaders(('a', 'b'), ('c', 'd')),
                Number = new BlockCodeNumber([12341.12314f, 1239104.1231f]),
                NumberNullable = 1,
                NumberNullableNull = null
            },
            Bit = 1,
            Number = 3214,
            NumberNullable = 3214,
            NumberNullableNull = null,
            Boolean = new BlockCodeBoolean([true, false, true, false]),
            NumberNamed = 31241,
            NumberNullableNamed = 3212131,
            NumberNullableNullNamed = null,
            String = "some",
            TestData = new TestDataDto(),
            TestDataNullable = new TestDataDto
            {
                Number = 1,
                DataType = EBlockCodeDataType.D
            },
            TestDataNullableNull = null
        };
        return src;
    }

    public record TestDto
    {
        public BlockCodeNumber Number { get; set; }

        [BlockCodePropertyName("Some")] public BlockCodeNumber NumberNamed { get; set; }

        public BlockCodeBit Bit { get; set; }

        public BlockCodeNumber? NumberNullable { get; set; }
        public BlockCodeNumber? NumberNullableNull { get; set; }

        [BlockCodePropertyName("SNn")] public BlockCodeNumber? NumberNullableNullNamed { get; set; }

        [BlockCodePropertyName("SNnv")] public BlockCodeNumber? NumberNullableNamed { get; set; }

        public BlockCodeString String { get; set; }

        public BlockCodeBoolean Boolean { get; set; }

        public TestDataDto TestData { get; set; } = null!;
        public TestDataDto? TestDataNullable { get; set; }
        public TestDataDto? TestDataNullableNull { get; set; }

        [BlockCodePropertyName("TD")] public required TestDataDto TestDataNamed { get; set; }
    }

    public record TestDataDto : BlockCodeDataBlockBase
    {
        public BlockCodeNumber Number { get; set; }
        public BlockCodeNumber? NumberNullable { get; set; }
        public BlockCodeNumber? NumberNullableNull { get; set; }
    }

    private sealed class BlockCodePropsConverter<TVal> : JsonConverter<TVal> where TVal : IBlockCodeValue
    {
        private static BlockCodeConverterOptions Converter { get; } = new();

        public override TVal? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var val = reader.GetString();
            if (val == null)
            {
                return default;
            }

            return (TVal?)Converter.Converters[typeToConvert].Deserialize(val, null);
        }

        public override void Write(Utf8JsonWriter writer, TVal value, JsonSerializerOptions options)
        {
            var val = value.GetValue;
            writer.WriteStringValue(val);
        }
    }

    private class NoPropertiesDto
    {
    }

    private class OnlyPlainPropertiesDto
    {
        public int Id { get; set; }
    }

    private record InnerDataDto : BlockCodeDataBlockBase
    {
        public BlockCodeNumber Number { get; set; }
    }

    private record OuterDataDto : BlockCodeDataBlockBase
    {
        public InnerDataDto Nested { get; set; } = new();
    }

    private record DtoWithNestedData
    {
        public OuterDataDto Block { get; set; } = new();
    }
}
