using System.Diagnostics;
using System.Text.Json;
using AwesomeAssertions;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Extensions;
using SmartHome.BlockCode.Types;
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
        const int repeats = 100_000;
        var storage = new LinkedList<string>();
        var src = CreateTestDto();

        // ACT:
        var jsonBytesUtf8 = JsonSerializer.SerializeToUtf8Bytes(src);
        var jsonBytesAscii = BlockCodeCulture.Encoding.GetBytes(JsonSerializer.Serialize(src));
        var blockCodeBytes = _serializerDefault.SerializeToBytes(src);

        var jsonBytesTimes = CheckTime(() => JsonSerializer.Serialize(jsonBytesUtf8), repeats).ToArray();
        var blockCodeTimes = CheckTime(() => _serializerDefault.SerializeToString(src), repeats).ToArray();

        // ASSERT:
        TestContext.WriteLine($"Json utf-8: {jsonBytesUtf8.Length} bytes");
        TestContext.WriteLine($"Json ascii: {jsonBytesAscii.Length} bytes");
        TestContext.WriteLine($"BlockCode: {blockCodeBytes.Length} bytes");

        WriteStats(jsonBytesTimes, "json");
        WriteStats(blockCodeTimes, "block-code");

        storage.LongCount().Should().Be(repeats * 2);

        return;

        IEnumerable<(TimeSpan, int)> CheckTime(Func<string> act, int repeates)
        {
            foreach (var i in Enumerable.Range(0, repeates))
            {
                var sw = Stopwatch.StartNew();
                var res = act();
                sw.Stop();
                storage.AddLast(res);
                yield return (sw.Elapsed, i);
            }
        }

        void WriteStats((TimeSpan, int)[] times, string desc)
        {
            var max = times.MaxBy(x => x.Item1);
            var min = times.MinBy(x => x.Item1);
            var med = times.Sum(x => x.Item1.TotalMilliseconds) / times.Length;
            var median = times[times.Length / 2].Item1;

            var numOfGreater = Convert.ToDouble(times.Count(x => x.Item1.TotalMilliseconds > med));
            var numOfLess = Convert.ToDouble(times.Count(x => x.Item1.TotalMilliseconds < med));
            var numOfEq = Convert.ToDouble(times.Count(x => Math.Abs(x.Item1.TotalMilliseconds - med) < 0.0001));

            TestContext.WriteLine();
            TestContext.WriteLine("------------------");
            TestContext.WriteLine($"Results for {desc} with {times.Length} num of actions:");
            TestContext.WriteLine($" * max - {max.Item1.TotalMilliseconds}ms on iteration #{max.Item2}");
            TestContext.WriteLine($" * min - {min.Item1.TotalMilliseconds}ms on iteration #{min.Item2}");
            TestContext.WriteLine($" * med - {med}ms");
            TestContext.WriteLine($" * median - {median.TotalMilliseconds}ms");
            TestContext.WriteLine(
                $" * num of elements greater then med - {numOfGreater} ({numOfGreater / Convert.ToDouble(times.Length * 100.0)}%)");
            TestContext.WriteLine(
                $" * num of elements lesser then med - {numOfLess} ({numOfLess / Convert.ToDouble(times.Length) * 100.0}%)");
            TestContext.WriteLine(
                $" * num of elements equal med - {numOfEq} ({numOfEq / Convert.ToDouble(times.Length) * 100.0}%)");
            TestContext.WriteLine("------------------");
            TestContext.WriteLine();
        }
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
}