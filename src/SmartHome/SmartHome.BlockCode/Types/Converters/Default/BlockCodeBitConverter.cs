using JetBrains.Annotations;
using SmartHome.BlockCode.Parsing;
using SmartHome.BlockCode.Types.Converters.Exceptions;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Types.Converters.Default;

/// <summary>
///     The <see cref="BlockCodeBit" /> converter.
/// </summary>
[PublicAPI]
public sealed class BlockCodeBitConverter : BlockCodeTypeConverter<BlockCodeBit>
{
    /// <inheritdoc />
    public override string? Serialize(BlockCodeBit value, ValuePropertyInfo? propertyInfo)
    {
        return value.GetValue;
    }

    /// <inheritdoc />
    public override BlockCodeBit DeserializeVal(string line, ValuePropertyInfo? propertyInfo)
    {
        BlockCodeConverterException<BlockCodeBit>.ThrowIfNull(line);

        var trimmed = line.Trim();

        if (trimmed == string.Empty)
        {
            return new BlockCodeBit([]);
        }

        if (BlockCodeCulture.IsNullSymbol(trimmed))
        {
            return BlockCodeBit.Default;
        }

        return new BlockCodeBit(trimmed
            .Split(BlockCodeCulture.ArraySeparator)
            .Select(Parse)
            .ToArray());
    }

    private static ulong? Parse(string src)
    {
        var trimmed = src.Trim();

        if (ulong.TryParse(trimmed, out var result))
        {
            return result;
        }

        if (trimmed == BlockCodeCulture.Null)
        {
            return null;
        }

        throw new BlockCodeConverterException<BlockCodeBit>(src);
    }
}

/// <summary>
///     The <see cref="BlockCodeBit" /> converter.
/// </summary>
[PublicAPI]
public sealed class BlockCodeBitNullableConverter : BlockCodeTypeConverter<BlockCodeBit?>
{
    private readonly BlockCodeBitConverter _baseConverter = new();

    /// <inheritdoc />
    public override string? Serialize(BlockCodeBit? value, ValuePropertyInfo? propertyInfo)
    {
        return value?.GetValue;
    }

    /// <inheritdoc />
    public override BlockCodeBit? DeserializeVal(string line, ValuePropertyInfo? propertyInfo)
    {
        return _baseConverter.DeserializeVal(line, propertyInfo);
    }
}