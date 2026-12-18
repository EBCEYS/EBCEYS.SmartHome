using JetBrains.Annotations;
using SmartHome.BlockCode.Exception;
using SmartHome.BlockCode.Parsing;

namespace SmartHome.BlockCode.Types.Converters;

/// <inheritdoc />
[PublicAPI]
public class BlockCodeConverter(BlockCodeConverterOptions opts) : IBlockCodeConverter
{
    /// <inheritdoc />
    public object? ConvertTo(string? value, ValuePropertyInfo targetType)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : Convert(value, targetType);
    }

    /// <inheritdoc />
    public string? ConvertFrom(object? value, ValuePropertyInfo valueType)
    {
        if (value == null)
        {
            return null;
        }

        return opts.Converters.TryGetValue(valueType.Type, out var converter)
            ? converter.Serialize(value, valueType)
            : throw new BlockCodeSerializerException($"Not found converter for type {valueType.Type.FullName}");
    }

    private object? Convert(string value, ValuePropertyInfo targetType)
    {
        return opts.Converters.TryGetValue(targetType.Type, out var converter)
            ? converter.Deserialize(value, targetType)
            : throw new BlockCodeSerializerException($"Not found converter for type {targetType.Type.FullName}");
    }
}