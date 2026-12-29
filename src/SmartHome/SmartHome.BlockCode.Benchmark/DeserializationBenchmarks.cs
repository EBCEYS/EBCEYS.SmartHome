using System.Text.Json;
using System.Text.Json.Serialization;
using BenchmarkDotNet.Attributes;
using SmartHome.BlockCode.Benchmark.Entities;
using SmartHome.BlockCode.Extensions;
using SmartHome.BlockCode.Parsing.Parser;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Benchmark;

[MemoryDiagnoser]
public class DeserializationBenchmarks
{
    private static readonly BlockCodeSerializer Serializer = new(new BlockCodeSerializerOptions
    {
        WriteIntended = false,
        ParserOptions = new BlockCodeParserOptions
        {
            UseCache = true
        }
    });

    private static readonly JsonSerializerOptions JsonOptions = new()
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
            new BlockCodePropsConverter<BlockCodeBytes>(),
            new DataBlockHeadersConverter(),
            new DataBlockKeyConverter(),
            new DataBlockValueConverter()
        }
    };

    private static BlockCodeNumber Number => new([1.0, 2.555, null, 3.123141, 4.67647]);
    private static BlockCodeBoolean Bool => new([true, false, null, true, false]);
    private static BlockCodeBit Bit => new(1, 1412312, 432523, 512414, null, 12312411);
    private static BlockCodeBytes Bytes => new("Some body once told me the world is gonna roll you.");

    private static byte[] NumberB { get; } = SerializeBlockCode(new TestEntityNumber { Num = Number });
    private static byte[] NumberJ { get; } = SerializeJson(new TestEntityNumber { Num = Number });
    private static byte[] NumberNamedB { get; } = SerializeBlockCode(new TestEntityNumberWithName { Number = Number });
    private static byte[] NumberNamedJ { get; } = SerializeJson(new TestEntityNumberWithName { Number = Number });

    private static byte[] ENumberB { get; } = SerializeBlockCode(BlockCodeCase<BlockCodeNumber>.Create(() => Number));
    private static byte[] ENumberJ { get; } = SerializeJson(BlockCodeCase<BlockCodeNumber>.Create(() => Number));

    private static byte[] EBitB { get; } = SerializeBlockCode(BlockCodeCase<BlockCodeBit>.Create(() => Bit));
    private static byte[] EBitJ { get; } = SerializeJson(BlockCodeCase<BlockCodeBit>.Create(() => Bit));

    private static byte[] EBoolB { get; } = SerializeBlockCode(BlockCodeCase<BlockCodeBoolean>.Create(() => Bool));
    private static byte[] EBoolJ { get; } = SerializeJson(BlockCodeCase<BlockCodeBoolean>.Create(() => Bool));

    private static byte[] EBytesB { get; } = SerializeBlockCode(BlockCodeCase<BlockCodeBytes>.Create(() => Bytes));
    private static byte[] EBytesJ { get; } = SerializeJson(BlockCodeCase<BlockCodeBytes>.Create(() => Bytes));

    private static byte[] SerializeJson<T>(T entry)
    {
        return JsonSerializer.SerializeToUtf8Bytes(entry, JsonOptions);
    }

    private static byte[] SerializeBlockCode<T>(T entry)
    {
        return Serializer.SerializeToBytes(entry!);
    }

    private static T DeserializeJson<T>(byte[] bytes)
    {
        return JsonSerializer.Deserialize<T>(bytes, JsonOptions)!;
    }

    private static T DeserializeBlockCode<T>(byte[] bytes)
    {
        return Serializer.Deserialize<T>(bytes)!;
    }

    [Benchmark]
    public TestEntityNumber TestEntityNumberBlockCode()
    {
        return DeserializeBlockCode<TestEntityNumber>(NumberB);
    }

    [Benchmark]
    public TestEntityNumber TestEntityNumberJson()
    {
        return DeserializeJson<TestEntityNumber>(NumberJ);
    }

    [Benchmark]
    public TestEntityNumberWithName TestEntityNumberNameBlockCode()
    {
        return DeserializeBlockCode<TestEntityNumberWithName>(NumberNamedB);
    }

    [Benchmark]
    public TestEntityNumberWithName TestEntityNumberNameJson()
    {
        return DeserializeJson<TestEntityNumberWithName>(NumberNamedJ);
    }

    [Benchmark]
    public BlockCodeCase<BlockCodeNumber> NumberBlockCode()
    {
        return DeserializeBlockCode<BlockCodeCase<BlockCodeNumber>>(ENumberB);
    }

    [Benchmark]
    public BlockCodeCase<BlockCodeNumber> NumberJson()
    {
        return DeserializeJson<BlockCodeCase<BlockCodeNumber>>(ENumberJ);
    }

    [Benchmark]
    public BlockCodeCase<BlockCodeBit> BitBlockCode()
    {
        return DeserializeBlockCode<BlockCodeCase<BlockCodeBit>>(EBitB);
    }

    [Benchmark]
    public BlockCodeCase<BlockCodeBit> BitJson()
    {
        return DeserializeJson<BlockCodeCase<BlockCodeBit>>(EBitJ);
    }

    [Benchmark]
    public BlockCodeCase<BlockCodeBytes> BytesBlockCode()
    {
        return DeserializeBlockCode<BlockCodeCase<BlockCodeBytes>>(EBytesB);
    }

    [Benchmark]
    public BlockCodeCase<BlockCodeBytes> BytesJson()
    {
        return DeserializeJson<BlockCodeCase<BlockCodeBytes>>(EBytesJ);
    }

    [Benchmark]
    public BlockCodeCase<BlockCodeBoolean> BoolBlockCode()
    {
        return DeserializeBlockCode<BlockCodeCase<BlockCodeBoolean>>(EBoolB);
    }

    [Benchmark]
    public BlockCodeCase<BlockCodeBoolean> BoolJson()
    {
        return DeserializeJson<BlockCodeCase<BlockCodeBoolean>>(EBoolJ);
    }
}