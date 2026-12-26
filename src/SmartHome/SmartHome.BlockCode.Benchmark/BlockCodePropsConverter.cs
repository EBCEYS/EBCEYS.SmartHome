using System.Text.Json;
using System.Text.Json.Serialization;
using SmartHome.BlockCode.Types.Converters;
using SmartHome.BlockCode.Types.DataBlocks;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Benchmark;

public sealed class BlockCodePropsConverter<TVal> : JsonConverter<TVal> where TVal : IBlockCodeValue
{
    // ReSharper disable once StaticMemberInGenericType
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

public class DataBlockHeadersConverter : JsonConverter<DataBlockHeaders>
{
    public override DataBlockHeaders? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var dict = JsonSerializer.Deserialize<Dictionary<char, char>>(ref reader, options)
            ?.ToDictionary(x => new DataBlockHeaderKey(x.Key), x => new DataBlockHeaderValue(x.Value));
        if (dict == null)
        {
            return null;
        }

        return new DataBlockHeaders(dict);
    }

    public override void Write(Utf8JsonWriter writer, DataBlockHeaders value, JsonSerializerOptions options)
    {
        var dict = value.ToDictionary();
        writer.WriteStartObject();
        foreach (var item in dict)
        {
            writer.WriteString([item.Key], [item.Value]);
        }

        writer.WriteEndObject();
    }
}