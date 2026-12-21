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
        BlockCodeConverterException<BlockCodeBit>.ThrowIfNullOrWhiteSpace(line);

        if (line.Trim() == BlockCodeCulture.Null)
        {
            return BlockCodeBit.Default;
        }

        return new BlockCodeBit(line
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
    /// <inheritdoc />
    public override string? Serialize(BlockCodeBit? value, ValuePropertyInfo? propertyInfo)
    {
        return value?.GetValue;
    }

    /// <inheritdoc />
    public override BlockCodeBit? DeserializeVal(string line, ValuePropertyInfo? propertyInfo)
    {
        if (string.IsNullOrWhiteSpace(line) || line == BlockCodeCulture.Null)
        {
            return null;
        }

        return new BlockCodeBitConverter().DeserializeVal(line, propertyInfo);
    }
}