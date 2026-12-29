using JetBrains.Annotations;
using SmartHome.BlockCode.Parsing;
using SmartHome.BlockCode.Types.Converters.Exceptions;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Types.Converters.Default;

/// <summary>
///     The <see cref="BlockCodeBytes" /> converter.
/// </summary>
[PublicAPI]
public sealed class BlockCodeBytesConverter : BlockCodeTypeConverter<BlockCodeBytes>
{
    /// <inheritdoc />
    public override string? Serialize(BlockCodeBytes value, ValuePropertyInfo? propertyInfo)
    {
        return value.GetValue;
    }

    /// <inheritdoc />
    public override BlockCodeBytes DeserializeVal(string line, ValuePropertyInfo? propertyInfo)
    {
        BlockCodeConverterException<BlockCodeBytes>.ThrowIfNull(line);

        var trimmed = line.Trim();

        if (trimmed == string.Empty)
        {
            return new BlockCodeBytes([]);
        }

        if (BlockCodeCulture.IsNullSymbol(trimmed))
        {
            return BlockCodeBytes.Default;
        }

        return ConvertFromHexStringOrThrow(trimmed);
    }

    private static BlockCodeBytes ConvertFromHexStringOrThrow(string line)
    {
        var trimmed = line.Trim();
        if (trimmed == string.Empty)
        {
            return new BlockCodeBytes([]);
        }

        try
        {
            return Convert.FromHexString(trimmed);
        }
        catch (FormatException)
        {
            throw new BlockCodeConverterException<BlockCodeBytes>(line);
        }
    }
}

/// <summary>
///     The <see cref="BlockCodeBytes" /> converter.
/// </summary>
[PublicAPI]
public sealed class BlockCodeBytesNullableConverter : BlockCodeTypeConverter<BlockCodeBytes?>
{
    private readonly BlockCodeBytesConverter _baseConverter = new();

    /// <inheritdoc />
    public override string? Serialize(BlockCodeBytes? value, ValuePropertyInfo? propertyInfo)
    {
        return value?.GetValue;
    }

    /// <inheritdoc />
    public override BlockCodeBytes? DeserializeVal(string line, ValuePropertyInfo? propertyInfo)
    {
        return _baseConverter.DeserializeVal(line, propertyInfo);
    }
}