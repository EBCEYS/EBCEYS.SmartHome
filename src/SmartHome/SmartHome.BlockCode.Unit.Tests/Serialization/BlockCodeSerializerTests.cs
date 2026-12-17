using AwesomeAssertions;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Extensions;
using SmartHome.BlockCode.Types;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Unit.Tests.Serialization;

public class BlockCodeSerializerTests : TestBase
{
    private BlockCodeSerializer _serializer = null!;

    [SetUp]
    public void Setup()
    {
        _serializer = new BlockCodeSerializer(new BlockCodeSerializerOptions
        {
            WriteIntended = true
        });
    }

    [Test]
    public void When_SerializeToString_With_DefaultTestDto_Result_Serialized()
    {
        // ARRANGE:
        var src = new TestDto();

        // ACT:
        var str = _serializer.SerializeToString(src);
        TestContext.WriteLine("Serialized:\n" + str);
        var des = _serializer.Deserialize<TestDto>(str);
        TestContext.WriteLine("Deserialized:\n" + _serializer.SerializeToString(des!));

        // ASSERT:
        des.Should().NotBeNull();
        des.Should().BeEquivalentTo(src);
    }

    public record TestDto
    {
        public BlockCodeNumber Number { get; set; } = new([1, 23, 4]);

        [BlockCodePropertyName("Some")] public BlockCodeNumber NumberNamed { get; set; }

        public BlockCodeBit Bit { get; set; } = 1;

        public BlockCodeNumber? NumberNullable { get; set; } = 1;
        public BlockCodeNumber? NumberNullableNull { get; set; } = null;

        [BlockCodePropertyName("SNn")] public BlockCodeNumber? NumberNullableNullNamed { get; set; } = null;

        [BlockCodePropertyName("SNnv")] public BlockCodeNumber? NumberNullableNamed { get; set; } = 1234;

        public BlockCodeString String { get; set; } = "some";

        public BlockCodeBoolean Boolean { get; set; } = new([true, false]);

        public TestDataDto TestData { get; set; } = new();
        public TestDataDto? TestDataNullable { get; set; } = new();
        public TestDataDto? TestDataNullableNull { get; set; } = null;

        [BlockCodePropertyName("TD")] public TestDataDto TestDataNamed { get; set; } = new();
    }

    public record TestDataDto : BlockCodeDataBlockBase
    {
        public override EBlockCodeDataType? DataType => EBlockCodeDataType.D;

        public override IReadOnlyDictionary<char, char> AdditionalHeaders { get; } = new Dictionary<char, char>
        {
            ['A'] = 'A'
        };

        public BlockCodeNumber Number { get; set; } = 1;
        public BlockCodeNumber? NumberNullable { get; set; } = 1;
        public BlockCodeNumber? NumberNullableNull { get; set; } = null;
    }
}