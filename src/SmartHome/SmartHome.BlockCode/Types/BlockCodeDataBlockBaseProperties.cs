using System.Reflection;
using JetBrains.Annotations;

namespace SmartHome.BlockCode.Types;

/// <summary>
///     The <see cref="BlockCodeDataBlockBase" /> properties.
/// </summary>
/// <param name="data">The data property.</param>
/// <param name="headers">The headers property.</param>
[PublicAPI]
public readonly struct BlockCodeDataBlockBaseProperties(PropertyInfo data, PropertyInfo headers)
{
    /// <summary>
    ///     The data property.
    /// </summary>
    public PropertyInfo Data { get; } = data;

    /// <summary>
    ///     The headers property.
    /// </summary>
    public PropertyInfo Headers { get; } = headers;

    /// <summary>
    ///     Gets the <see cref="Data" /> and <see cref="Headers" /> values from specified <paramref name="instance" />.
    /// </summary>
    /// <param name="instance">The instance.</param>
    /// <returns>The data and headers values.</returns>
    public (EBlockCodeDataType? Data, DataBlockHeaders? Headers) GetValues(object? instance)
    {
        if (instance is BlockCodeDataBlockBase b)
        {
            return (b.DataType, b.AdditionalHeaders);
        }

        return ((EBlockCodeDataType?)Data.GetValue(instance),
            (DataBlockHeaders?)Headers.GetValue(instance));
    }

    /// <summary>
    ///     Sets the data and headers values to <paramref name="instance" />.
    /// </summary>
    /// <param name="data">The data.</param>
    /// <param name="headers">The headers.</param>
    /// <param name="instance">The instance.</param>
    public void SetValuesTyped(EBlockCodeDataType? data, DataBlockHeaders? headers, object? instance)
    {
        SetValues(data, headers, instance);
    }

    /// <summary>
    ///     Sets the data and headers values to <paramref name="instance" />.
    /// </summary>
    /// <param name="data">The data.</param>
    /// <param name="headers">The headers.</param>
    /// <param name="instance">The instance.</param>
    public void SetValues(object? data, object? headers, object? instance)
    {
        Data.SetValue(instance, data);
        Headers.SetValue(instance, headers);
    }
}