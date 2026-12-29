using JetBrains.Annotations;
using SmartHome.BlockCode.Parsing;
using SmartHome.BlockCode.Types.Converters.Exceptions;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Types.Converters.Default;

/// <summary>
///     The <see cref="BlockCodeNumber" /> converter.
/// </summary>
[PublicAPI]
public sealed class BlockCodeNumberConverter : BlockCodeTypeConverter<BlockCodeNumber>
{
    /// <inheritdoc />
    public override string? Serialize(BlockCodeNumber value, ValuePropertyInfo? propertyInfo)
    {
        return value.GetValue;
    }

    /// <inheritdoc />
    public override BlockCodeNumber DeserializeVal(string line, ValuePropertyInfo? propertyInfo)
    {
        BlockCodeConverterException<BlockCodeNumber>.ThrowIfNull(line);
        var trimmed = line.Trim();

        if (trimmed == string.Empty)
        {
            return new BlockCodeNumber(Array.Empty<double>());
        }

        if (BlockCodeCulture.IsNullSymbol(trimmed))
        {
            return BlockCodeNumber.Default;
        }

        var nums = trimmed.Split(BlockCodeCulture.ArraySeparator)
            .Select(x => x.Trim())
            .Select(Parse)
            .ToArray();
        return new BlockCodeNumber(nums);
    }

    private static double? Parse(string src)
    {
        if (double.TryParse(src, BlockCodeCulture.Instance, out var result))
        {
            return result;
        }

        if (BlockCodeCulture.IsNullSymbol(src))
        {
            return null;
        }

        throw new BlockCodeConverterException<BlockCodeNumber>(src);
    }
}

/// <summary>
///     The <see cref="BlockCodeNumber" /> converter.
/// </summary>
[PublicAPI]
public sealed class BlockCodeNumberNullableConverter : BlockCodeTypeConverter<BlockCodeNumber?>
{
    private readonly BlockCodeNumberConverter _baseConverter = new();

    /// <inheritdoc />
    public override string? Serialize(BlockCodeNumber? value, ValuePropertyInfo? propertyInfo)
    {
        return value?.GetValue;
    }

    /// <inheritdoc />
    public override BlockCodeNumber? DeserializeVal(string line, ValuePropertyInfo? propertyInfo)
    {
        return _baseConverter.DeserializeVal(line, propertyInfo);
    }
}