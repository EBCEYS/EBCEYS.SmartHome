using JetBrains.Annotations;

namespace SmartHome.BlockCode;

/// <summary>
///     The block code serializer interface.
/// </summary>
[PublicAPI]
public interface IBlockCodeSerializer
{
    /// <summary>
    ///     Serializes the specified <paramref name="value" /> to <paramref name="target" /> stream.
    /// </summary>
    /// <param name="target">The target stream.</param>
    /// <param name="type">The value type.</param>
    /// <param name="value">The value to be serialized.</param>
    /// <returns>The num of serialized bytes.</returns>
    int Serialize(Stream target, Type type, object value);

    /// <summary>
    ///     Deserializes the <paramref name="type" /> object instance from <paramref name="source" />.
    /// </summary>
    /// <param name="source">The source with data to be deserialized.</param>
    /// <param name="type">The expected deserialization object type.</param>
    /// <returns>The deserialized object.</returns>
    object? Deserialize(Stream source, Type type);
}