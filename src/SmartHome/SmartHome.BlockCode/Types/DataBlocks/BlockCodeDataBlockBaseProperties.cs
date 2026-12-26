using System.Reflection;
using JetBrains.Annotations;

namespace SmartHome.BlockCode.Types.DataBlocks;

/// <summary>
///     The <see cref="BlockCodeDataBlockBase" /> properties.
/// </summary>
/// <param name="headers">The headers property.</param>
[PublicAPI]
public readonly struct BlockCodeDataBlockBaseProperties(PropertyInfo headers)
{
    /// <summary>
    ///     The headers property.
    /// </summary>
    public PropertyInfo Headers { get; } = headers;

    /// <summary>
    ///     Gets the and <see cref="Headers" /> values from specified <paramref name="instance" />.
    /// </summary>
    /// <param name="instance">The instance.</param>
    /// <returns>The data and headers values.</returns>
    public DataBlockHeaders? GetValues(object? instance)
    {
        if (instance is BlockCodeDataBlockBase b)
        {
            return b.DataBlockHeaders;
        }

        return (DataBlockHeaders?)Headers.GetValue(instance);
    }

    /// <summary>
    ///     Sets the data and headers values to <paramref name="instance" />.
    /// </summary>
    /// <param name="headers">The headers.</param>
    /// <param name="instance">The instance.</param>
    public void SetValuesTyped(DataBlockHeaders? headers, object? instance)
    {
        SetValues(headers, instance);
    }

    /// <summary>
    ///     Sets the data and headers values to <paramref name="instance" />.
    /// </summary>
    /// <param name="headers">The headers.</param>
    /// <param name="instance">The instance.</param>
    public void SetValues(object? headers, object? instance)
    {
        Headers.SetValue(instance, headers);
    }
}