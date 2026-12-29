using System.Text.Json.Serialization;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Types.DataBlocks;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Benchmark.Entities;

public sealed record DataBlockEntity<T> : BlockCodeDataBlockBase where T : IBlockCodeValue
{
    public T? Value { get; init; }

    [BlockCodeIgnore] [JsonIgnore] public T? Value2 { get; init; }

    [BlockCodePropertyName("Val")]
    [JsonPropertyName("Val")]
    public T? Value3 { get; init; }

    public static DataBlockEntity<T> Create(Func<T> factory)
    {
        return new DataBlockEntity<T>
        {
            Value = factory(),
            Value2 = factory(),
            Value3 = factory(),
            DataBlockHeaders = new DataBlockHeaders(('a', 'b'), ('c', 'd'))
        };
    }
}