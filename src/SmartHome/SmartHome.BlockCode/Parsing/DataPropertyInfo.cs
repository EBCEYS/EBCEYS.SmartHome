using System.Diagnostics;
using System.Reflection;
using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Exception;
using SmartHome.BlockCode.Helpers;
using SmartHome.BlockCode.Parsing.Extensions;
using SmartHome.BlockCode.Types.DataBlocks;

namespace SmartHome.BlockCode.Parsing;

/// <summary>
///     The data property info.
/// </summary>
[PublicAPI]
[DebuggerDisplay("{Type} {Name}")]
public readonly struct DataPropertyInfo
{
    /// <summary>
    ///     The data property type.
    /// </summary>
    public Type Type => PropertyInfo.PropertyType;

    /// <summary>
    ///     The property info.
    /// </summary>
    public PropertyInfo PropertyInfo { get; } = null!;

    /// <summary>
    ///     The property name.
    /// </summary>
    public string Name { get; } = null!;

    /// <summary>
    ///     The property attributes.
    /// </summary>
    public BlockCodeContentAttribute[] Attributes { get; } = [];

    /// <summary>
    ///     Initiates the new instance of <see cref="DataPropertyInfo" />.
    /// </summary>
    /// <param name="prop">The property info.</param>
    /// <exception cref="BlockCodeSerializerException">If property type is not <see cref="BlockCodeDataBlockBase" />.</exception>
    /// <exception cref="ArgumentNullException">The <paramref name="prop" /> is null.</exception>
    public DataPropertyInfo(PropertyInfo prop)
    {
        ArgumentNullException.ThrowIfNull(prop);
        if (!prop.PropertyType.IsBlockCodeData())
        {
            throw new BlockCodeSerializerException(
                $"Property {prop.PropertyType}:{prop.Name} is not {nameof(BlockCodeDataBlockBase)}");
        }

        Attributes = prop.GetBlockCodeAttributes();
        Name = GetPropName(prop, Attributes);
        PropertyInfo = prop;
    }

    private static string GetPropName(PropertyInfo prop, IEnumerable<BlockCodeContentAttribute> attrs)
    {
        return (attrs.FirstOrDefault(x => x is BlockCodePropertyNameAttribute) as BlockCodePropertyNameAttribute)
            ?.Name ?? prop.Name;
    }

    /// <summary>
    ///     Gets the <see cref="BlockCodeDataBlockBase" /> from <paramref name="srcValue" /> as
    ///     <see cref="BlockCodeDataBlockBase" /> by <see cref="PropertyInfo" />.
    /// </summary>
    /// <param name="srcValue">The value to get property instance.</param>
    /// <exception cref="BlockCodeSerializerException">The property is not <see cref="BlockCodeDataBlockBase" />.</exception>
    public BlockCodeDataBlockBase? GetBase(object? srcValue)
    {
        if (srcValue is null)
        {
            return null;
        }

        var value = PropertyInfo.GetValue(srcValue);
        if (value is not BlockCodeDataBlockBase dataBlock)
        {
            if (PropertyInfo.PropertyType.IsBlockCodeData())
            {
                return null;
            }

            throw new BlockCodeSerializerException(
                $"Data property {Type}:{PropertyInfo.Name} is not {nameof(BlockCodeDataBlockBase)}!");
        }

        return dataBlock;
    }
}