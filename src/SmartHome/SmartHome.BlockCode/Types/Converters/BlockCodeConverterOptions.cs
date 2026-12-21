using System.Collections.Frozen;
using JetBrains.Annotations;
using SmartHome.BlockCode.Types.Converters.Default;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Types.Converters;

/// <summary>
///     The block code converter options.
/// </summary>
[PublicAPI]
public sealed record BlockCodeConverterOptions
{
    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeConverterOptions" />.
    /// </summary>
    /// <param name="converters">The converters.</param>
    /// <remarks>The <see cref="Converters" /> will be overwriten if specified in <paramref name="converters" />.</remarks>
    public BlockCodeConverterOptions(params BlockCodeTypeConverter[] converters)
    {
        var defaults = new Dictionary<Type, BlockCodeTypeConverter>(Defaults);
        foreach (var newConverter in converters)
        {
            defaults[newConverter.Type] = newConverter;
        }

        Converters = defaults.ToFrozenDictionary(x => x.Key, x => x.Value);
    }

    /// <summary>
    ///     The default converters.
    /// </summary>
    public static Dictionary<Type, BlockCodeTypeConverter> Defaults => new()
    {
        [typeof(BlockCodeBit)] = new BlockCodeBitConverter(),
        [typeof(BlockCodeBit?)] = new BlockCodeBitNullableConverter(),

        [typeof(BlockCodeBoolean)] = new BlockCodeBooleanConverter(),
        [typeof(BlockCodeBoolean?)] = new BlockCodeBooleanNullableConverter(),

        [typeof(BlockCodeNumber)] = new BlockCodeNumberConverter(),
        [typeof(BlockCodeNumber?)] = new BlockCodeNumberNullableConverter(),

        [typeof(BlockCodeString)] = new BlockCodeStringConverter(),
        [typeof(BlockCodeString?)] = new BlockCodeStringNullableConverter()
    };

    /// <summary>
    ///     The converters to type.
    /// </summary>
    public IReadOnlyDictionary<Type, BlockCodeTypeConverter> Converters { get; }
}