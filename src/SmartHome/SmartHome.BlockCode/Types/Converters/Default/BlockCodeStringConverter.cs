using JetBrains.Annotations;
using SmartHome.BlockCode.Parsing;
using SmartHome.BlockCode.Types.Converters.Exceptions;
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
        BlockCodeConverterException<BlockCodeString>.ThrowIfNullOrWhiteSpace(line);

        var trimmed = line.Trim();

        if (trimmed == BlockCodeCulture.Null)
        {
            return BlockCodeString.Default;
        }

        return ConvertFromHexStringOrThrow(trimmed);
    }

    private static BlockCodeString ConvertFromHexStringOrThrow(string line)
    {
        var trimmed = line.Trim();
        if (trimmed == string.Empty)
        {
            return new BlockCodeString([]);
        }

        try
        {
            return Convert.FromHexString(trimmed);
        }
        catch (FormatException)
        {
            throw new BlockCodeConverterException<BlockCodeString>(line);
        }
    }
}

/// <summary>
///     The <see cref="BlockCodeString" /> converter.
/// </summary>
[PublicAPI]
public sealed class BlockCodeStringNullableConverter : BlockCodeTypeConverter<BlockCodeString?>
{
    private readonly BlockCodeStringConverter _baseConverter = new();

    /// <inheritdoc />
    public override string? Serialize(BlockCodeString? value, ValuePropertyInfo? propertyInfo)
    {
        return value?.GetValue;
    }

    /// <inheritdoc />
    public override BlockCodeString? DeserializeVal(string line, ValuePropertyInfo? propertyInfo)
    {
        return _baseConverter.DeserializeVal(line, propertyInfo);
    }
}