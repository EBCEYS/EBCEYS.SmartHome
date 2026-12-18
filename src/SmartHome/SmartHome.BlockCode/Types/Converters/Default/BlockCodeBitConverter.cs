using JetBrains.Annotations;
using SmartHome.BlockCode.Parsing;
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
        if (line == BlockCodeCulture.Null)
        {
            return BlockCodeBit.Default;
        }

        return new BlockCodeBit(int.Parse(line, BlockCodeCulture.Instance));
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