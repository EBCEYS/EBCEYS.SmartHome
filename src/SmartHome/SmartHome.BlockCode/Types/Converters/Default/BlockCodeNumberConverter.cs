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
        if (line == BlockCodeCulture.Null)
        {
            return BlockCodeNumber.Default;
        }

        var nums = line.Split(BlockCodeCulture.ArraySeparator)
            .Select(x => x.Trim())
            .Select(Parse)
            .ToArray();
        return new BlockCodeNumber(nums);
    }

    private static float? Parse(string src)
    {
        if (float.TryParse(src, out var result))
        {
            return result;
        }

        if (src == BlockCodeCulture.Null)
        {
            return null;
        }

        throw new BlockCodeConverterException<BlockCodeBit>(src);
    }
}

/// <summary>
///     The <see cref="BlockCodeNumber" /> converter.
/// </summary>
[PublicAPI]
public sealed class BlockCodeNumberNullableConverter : BlockCodeTypeConverter<BlockCodeNumber?>
{
    /// <inheritdoc />
    public override string? Serialize(BlockCodeNumber? value, ValuePropertyInfo? propertyInfo)
    {
        return value?.GetValue;
    }

    /// <inheritdoc />
    public override BlockCodeNumber? DeserializeVal(string line, ValuePropertyInfo? propertyInfo)
    {
        if (string.IsNullOrWhiteSpace(line) || line == BlockCodeCulture.Null)
        {
            return null;
        }

        return new BlockCodeNumberConverter().DeserializeVal(line, propertyInfo);
    }
}