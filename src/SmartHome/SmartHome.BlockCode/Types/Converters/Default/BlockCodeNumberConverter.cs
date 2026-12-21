using JetBrains.Annotations;
using SmartHome.BlockCode.Parsing;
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
            .Select<string, float?>(x => x == BlockCodeCulture.Null ? null : float.Parse(x, BlockCodeCulture.Instance))
            .ToArray();
        return new BlockCodeNumber(nums);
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