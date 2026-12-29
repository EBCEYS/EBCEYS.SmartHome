using System.Diagnostics;
using System.Reflection;
using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Exception;
using SmartHome.BlockCode.Helpers;
using SmartHome.BlockCode.Parsing.Extensions;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Parsing;

/// <summary>
///     The value property info.
/// </summary>
[PublicAPI]
[DebuggerDisplay("{Type} {Name}")]
public readonly struct ValuePropertyInfo
{
    /// <summary>
    ///     The property value type.
    /// </summary>
    public Type Type => PropertyInfo.PropertyType;

    /// <summary>
    ///     The property info.
    /// </summary>
    public PropertyInfo PropertyInfo { get; }

    /// <summary>
    ///     The property name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    ///     The property attributes.
    /// </summary>
    public BlockCodeContentAttribute[] Attributes { get; }

    /// <summary>
    ///     Initiates the new instance of <see cref="ValuePropertyInfo" />.
    /// </summary>
    /// <param name="prop">The property info.</param>
    /// <exception cref="BlockCodeSerializerException">Property type is not <see cref="IBlockCodeValue" />.</exception>
    /// <exception cref="ArgumentNullException">The <paramref name="prop" /> is null.</exception>
    public ValuePropertyInfo(PropertyInfo prop)
    {
        ArgumentNullException.ThrowIfNull(prop);
        if (!prop.PropertyType.IsBlockCodeValue())
        {
            throw new BlockCodeSerializerException(
                $"Property {prop.PropertyType}:{prop.Name} is not {nameof(IBlockCodeValue)}");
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
    ///     Gets the <see cref="IBlockCodeValue" /> of <see cref="PropertyInfo" /> from <paramref name="srcValue" />.
    /// </summary>
    /// <param name="srcValue">The source value.</param>
    /// <exception cref="BlockCodeSerializerException">The property is not <see cref="IBlockCodeValue" />.</exception>
    public IBlockCodeValue? GetBase(object? srcValue)
    {
        if (srcValue is null)
        {
            return null;
        }

        var value = PropertyInfo.GetValue(srcValue);
        if (value is not IBlockCodeValue dataBlock)
        {
            if (PropertyInfo.PropertyType.IsBlockCodeValue())
            {
                return null;
            }

            throw new BlockCodeSerializerException(
                $"Data property {Type}:{PropertyInfo.Name} is not {nameof(IBlockCodeValue)}!");
        }

        return dataBlock;
    }
}