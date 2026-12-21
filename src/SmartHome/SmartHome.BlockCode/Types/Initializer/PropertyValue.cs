using System.Reflection;
using JetBrains.Annotations;

namespace SmartHome.BlockCode.Types.Initializer;

/// <summary>
///     The property value.
/// </summary>
/// <param name="value">The value.</param>
/// <param name="propertyInfo">Its property info.</param>
[PublicAPI]
public readonly struct PropertyValue(object? value, PropertyInfo propertyInfo) : IEquatable<PropertyValue>
{
    /// <summary>
    ///     The value.
    /// </summary>
    public object? Value { get; } = value;

    /// <summary>
    ///     The property info.
    /// </summary>
    public PropertyInfo PropertyInfo { get; } = propertyInfo;

    /// <summary>
    ///     Sets the property value to <paramref name="instance" />.
    /// </summary>
    /// <param name="instance"></param>
    public void Set(object? instance)
    {
        PropertyInfo.SetValue(instance, Value);
    }

    /// <inheritdoc />
    public bool Equals(PropertyValue other)
    {
        return PropertyInfo != null && other.PropertyInfo != null
                                    && PropertyInfo.Name.Equals(other.PropertyInfo.Name,
                                        StringComparison.InvariantCultureIgnoreCase)
                                    && PropertyInfo.PropertyType == other.PropertyInfo.PropertyType;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return obj is PropertyValue other && Equals(other);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return HashCode.Combine(PropertyInfo);
    }

    /// <summary>
    ///     Checks the equality of two <see cref="PropertyValue" />.
    /// </summary>
    public static bool operator ==(PropertyValue left, PropertyValue right)
    {
        return left.Equals(right);
    }

    /// <summary>
    ///     Checks the equality of two <see cref="PropertyValue" />.
    /// </summary>
    public static bool operator !=(PropertyValue left, PropertyValue right)
    {
        return !(left == right);
    }
}