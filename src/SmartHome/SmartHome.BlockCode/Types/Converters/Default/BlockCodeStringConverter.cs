using JetBrains.Annotations;
using SmartHome.BlockCode.Parsing;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Types.Converters.Default;

/// <summary>
///     The <see cref="BlockCodeString" /> converter.
/// </summary>
[PublicAPI]
public sealed class BlockCodeStringConverter : BlockCodeTypeConverter<BlockCodeString>
{
    /// <inheritdoc />
    public override string? Serialize(BlockCodeString value, ValuePropertyInfo? propertyInfo)
    {
        return value.GetValue;
    }

    /// <inheritdoc />
    public override BlockCodeString DeserializeVal(string line, ValuePropertyInfo? propertyInfo)
    {
        if (line == BlockCodeCulture.Null)
        {
            return BlockCodeString.Default;
        }

        return new BlockCodeString(line.Trim('"').Replace("\\;", ";"));
    }
}

/// <summary>
///     The <see cref="BlockCodeString" /> converter.
/// </summary>
[PublicAPI]
public sealed class BlockCodeStringNullableConverter : BlockCodeTypeConverter<BlockCodeString?>
{
    /// <inheritdoc />
    public override string? Serialize(BlockCodeString? value, ValuePropertyInfo? propertyInfo)
    {
        return value?.GetValue;
    }

    /// <inheritdoc />
    public override BlockCodeString? DeserializeVal(string line, ValuePropertyInfo? propertyInfo)
    {
        if (string.IsNullOrWhiteSpace(line) || line == BlockCodeCulture.Null)
        {
            return null;
        }

        return new BlockCodeStringConverter().DeserializeVal(line, propertyInfo);
    }
}