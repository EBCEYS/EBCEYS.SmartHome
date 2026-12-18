using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using JetBrains.Annotations;

namespace SmartHome.BlockCode.Types.Initializer;

/// <summary>
///     The instance parameters dictionary.
/// </summary>
/// <remarks>Key:Property name</remarks>
[PublicAPI]
public sealed class InstanceParameters : HashSet<PropertyValue>
{
    /// <summary>
    ///     Initiates the new instance of <see cref="InstanceParameters" />.
    /// </summary>
    public InstanceParameters() : base(InstanceParametersEqualityComparer.Instance)
    { }

    /// <summary>
    ///     Initiates the new instance of <see cref="InstanceParameters" />.
    /// </summary>
    /// <param name="parameters">The source parameters.</param>
    public InstanceParameters(IEnumerable<PropertyValue> parameters) : base(parameters,
        InstanceParametersEqualityComparer.Instance)
    { }

    /// <summary>
    ///     Tries to get <paramref name="value" /> by <paramref name="info" />.
    /// </summary>
    /// <param name="info">The info.</param>
    /// <param name="value">The value.</param>
    /// <returns>true if the value has been found; otherwise false.</returns>
    public bool TryGetPropertyValue(PropertyInfo info, [NotNullWhen(true)] out PropertyValue? value)
    {
        var fnd = this.FirstOrDefault(x =>
            x.PropertyInfo.Name == info.Name && x.PropertyInfo.PropertyType == info.PropertyType);
        if (fnd != default)
        {
            value = fnd;
            return true;
        }

        value = null;
        return false;
    }

    private class InstanceParametersEqualityComparer : IEqualityComparer<PropertyValue>
    {
        public static IEqualityComparer<PropertyValue> Instance => new InstanceParametersEqualityComparer();

        public bool Equals(PropertyValue x, PropertyValue y)
        {
            return x == y;
        }

        public int GetHashCode(PropertyValue obj)
        {
            return obj.GetHashCode();
        }
    }
}