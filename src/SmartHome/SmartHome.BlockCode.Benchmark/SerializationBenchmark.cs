using System.Collections.Frozen;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;
using SmartHome.BlockCode.Benchmark.Entities;
using SmartHome.BlockCode.Extensions;
using SmartHome.BlockCode.Parsing.Parser;
using SmartHome.BlockCode.Types;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Benchmark;

[MemoryDiagnoser]
[Config(typeof(Config))]
public class SerializationBenchmark
{
    private readonly JsonSerializerOptions _jsonSettings;
    private readonly BlockCodeSerializer _serializerDefault;

    public SerializationBenchmark()
    {
        _serializerDefault = new BlockCodeSerializer(new BlockCodeSerializerOptions
        {
            WriteIntended = false,
            ParserOptions = new BlockCodeParserOptions
            {
                UseCache = true
            }
        });

        _jsonSettings = new JsonSerializerOptions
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
    }

    private static BlockCodeNumber Number => new([1.0, 2.555, null, 3.123141, 4.67647]);
    private static BlockCodeBoolean Bool => new([true, false, null, true, false]);
    private static BlockCodeBit Bit => new(1, 1412312, 432523, 512414, null, 12312411);
    private static BlockCodeBytes Bytes => new("Some body once told me the world is gonna roll you.");

    [Benchmark]
    public byte[] BenchTestEntityNumberDefault()
    {
        return _serializerDefault.SerializeToBytes(new TestEntityNumber
        {
            Num = Number
        });
    }

    [Benchmark]
    public byte[] BenchTestEntityNumberJson()
    {
        return JsonSerializer.SerializeToUtf8Bytes(new TestEntityNumber
        {
            Num = Number
        }, _jsonSettings);
    }

    [Benchmark]
    public byte[] BenchTestEntityNumberWithNameDefault()
    {
        return _serializerDefault.SerializeToBytes(new TestEntityNumberWithName
        {
            Number = Number
        });
    }

    [Benchmark]
    public byte[] BenchTestEntityNumberWithNameJson()
    {
        return JsonSerializer.SerializeToUtf8Bytes(new TestEntityNumberWithName
        {
            Number = Number
        }, _jsonSettings);
    }

    [Benchmark]
    public byte[] BenchNumberDefault()
    {
        return _serializerDefault.SerializeToBytes(BlockCodeCase<BlockCodeNumber>.Create(() => Number));
    }

    [Benchmark]
    public byte[] BenchNumberJson()
    {
        return JsonSerializer.SerializeToUtf8Bytes(BlockCodeCase<BlockCodeNumber>.Create(() => Number), _jsonSettings);
    }

    [Benchmark]
    public byte[] BenchBoolDefault()
    {
        return _serializerDefault.SerializeToBytes(BlockCodeCase<BlockCodeBoolean>.Create(() => Bool));
    }

    [Benchmark]
    public byte[] BenchBoolJson()
    {
        return JsonSerializer.SerializeToUtf8Bytes(BlockCodeCase<BlockCodeBoolean>.Create(() => Bool), _jsonSettings);
    }

    [Benchmark]
    public byte[] BenchBitDefault()
    {
        return _serializerDefault.SerializeToBytes(BlockCodeCase<BlockCodeBit>.Create(() => Bit));
    }

    [Benchmark]
    public byte[] BenchBitJson()
    {
        return JsonSerializer.SerializeToUtf8Bytes(BlockCodeCase<BlockCodeBit>.Create(() => Bit), _jsonSettings);
    }

    [Benchmark]
    public byte[] BenchBytesDefault()
    {
        return _serializerDefault.SerializeToBytes(BlockCodeCase<BlockCodeBytes>.Create(() => Bytes));
    }

    [Benchmark]
    public byte[] BenchBytesJson()
    {
        return JsonSerializer.SerializeToUtf8Bytes(BlockCodeCase<BlockCodeBytes>.Create(() => Bytes), _jsonSettings);
    }

    private abstract class ResultColumn<TCaller> : IColumn
    {
        protected readonly FrozenDictionary<string, byte[]> Methods;

        protected ResultColumn(TCaller caller)
        {
            Methods = typeof(TCaller)
                .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(x => x.ReturnType == typeof(byte[]) && x.GetParameters().Length == 0)
                .Where(x => x.GetCustomAttribute<BenchmarkAttribute>() != null)
                .ToFrozenDictionary(x => x.Name, x => (byte[])x.Invoke(caller, null)!);
        }

        public string GetValue(Summary summary, BenchmarkCase benchmarkCase)
        {
            return ValueFactory(Methods[benchmarkCase.Descriptor.WorkloadMethod.Name]);
        }

        public string GetValue(Summary summary, BenchmarkCase benchmarkCase, SummaryStyle style)
        {
            return GetValue(summary, benchmarkCase);
        }

        public bool IsDefault(Summary summary, BenchmarkCase benchmarkCase)
        {
            return false;
        }

        public bool IsAvailable(Summary summary)
        {
            return true;
        }

        public string Id { get; } = null!;
        public abstract string ColumnName { get; }
        public bool AlwaysShow { get; } = true;
        public ColumnCategory Category { get; } = ColumnCategory.Custom;
        public abstract int PriorityInCategory { get; }
        public abstract bool IsNumeric { get; }
        public abstract UnitType UnitType { get; }
        public abstract string Legend { get; }

        protected abstract string ValueFactory(byte[] result);
    }

    private class LengthResultsColumn(SerializationBenchmark caller) : ResultColumn<SerializationBenchmark>(caller)
    {
        public override string ColumnName { get; } = "Results length";
        public override int PriorityInCategory { get; } = 1;
        public override bool IsNumeric { get; } = true;
        public override UnitType UnitType { get; } = UnitType.Size;
        public override string Legend { get; } = "The result's byte array length";

        protected override string ValueFactory(byte[] bytes)
        {
            return bytes.Length.ToString();
        }
    }

    private class ResValsColumn(SerializationBenchmark caller) : ResultColumn<SerializationBenchmark>(caller)
    {
        public override string ColumnName { get; } = "Results";
        public override int PriorityInCategory { get; } = 2;
        public override bool IsNumeric { get; } = false;
        public override UnitType UnitType { get; } = UnitType.Size;
        public override string Legend { get; } = "The serializing results";

        protected override string ValueFactory(byte[] result)
        {
            return BlockCodeCulture.Encoding.GetString(result);
        }
    }

    private class Config : ManualConfig
    {
        public Config()
        {
            var instance = new SerializationBenchmark();
            AddColumn(new LengthResultsColumn(instance));
            AddColumn(new ResValsColumn(instance));
        }
    }
}