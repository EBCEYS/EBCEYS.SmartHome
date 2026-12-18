using JetBrains.Annotations;
using SmartHome.BlockCode.Exception;
using SmartHome.BlockCode.Parsing;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Types.Converters.Default;

/// <summary>
///     The <see cref="BlockCodeBoolean" /> converter.
/// </summary>
[PublicAPI]
public sealed class BlockCodeBooleanConverter : BlockCodeTypeConverter<BlockCodeBoolean>
{
    /// <inheritdoc />
    public override string? Serialize(BlockCodeBoolean value, ValuePropertyInfo? propertyInfo)
    {
        return value.GetValue;
    }

    /// <inheritdoc />
    public override BlockCodeBoolean DeserializeVal(string line, ValuePropertyInfo? propertyInfo)
    {
        if (line == BlockCodeCulture.Null)
        {
            return BlockCodeBoolean.Default;
        }

        var bools = line.Split(BlockCodeCulture.ArraySeparator)
            .Select(x => x.Trim()[0])
            .Select<char, bool?>(x =>
            {
                return x switch
                {
                    't' => true,
                    'f' => false,
                    BlockCodeCulture.NullC => null,
                    _ => throw new BlockCodeSerializerException(
                        $"The value {x} could not be converter to element of {nameof(BlockCodeBoolean)}")
                };
            })
            .ToArray();

        return new BlockCodeBoolean(bools);
    }
}

/// <summary>
///     The <see cref="BlockCodeBoolean" /> converter.
/// </summary>
[PublicAPI]
public sealed class BlockCodeBooleanNullableConverter : BlockCodeTypeConverter<BlockCodeBoolean?>
{
    /// <inheritdoc />
    public override string? Serialize(BlockCodeBoolean? value, ValuePropertyInfo? propertyInfo)
    {
        return value?.GetValue;
    }

    /// <inheritdoc />
    public override BlockCodeBoolean? DeserializeVal(string line, ValuePropertyInfo? propertyInfo)
    {
        if (string.IsNullOrWhiteSpace(line) || line == BlockCodeCulture.Null)
        {
            return null;
        }

        return new BlockCodeBooleanConverter().DeserializeVal(line, propertyInfo);
    }
}