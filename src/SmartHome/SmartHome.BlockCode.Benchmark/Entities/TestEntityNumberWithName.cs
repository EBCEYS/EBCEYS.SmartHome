using System.Text.Json.Serialization;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Benchmark.Entities;

public sealed class TestEntityNumberWithName
{
    [BlockCodePropertyName("Num")]
    [JsonPropertyName("Num")]
    public BlockCodeNumber Number { get; init; }
}