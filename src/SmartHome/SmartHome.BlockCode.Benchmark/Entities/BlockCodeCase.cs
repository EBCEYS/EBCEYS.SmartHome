using System.Text.Json.Serialization;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Benchmark.Entities;

public sealed class BlockCodeCase<T> where T : IBlockCodeValue
{
    public T? Value { get; init; }

    [BlockCodeIgnore] [JsonIgnore] public T? Value2 { get; init; }

    public DataBlockEntity<T>? DataBlock { get; init; }

    public static BlockCodeCase<T> Create(Func<T> factory)
    {
        return new BlockCodeCase<T>
        {
            Value = factory(),
            Value2 = factory(),
            DataBlock = DataBlockEntity<T>.Create(factory)
        };
    }
}