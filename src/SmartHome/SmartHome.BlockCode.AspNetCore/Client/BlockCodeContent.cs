using System.Net;
using JetBrains.Annotations;

namespace SmartHome.BlockCode.AspNetCore.Client;

/// <summary>
///     The block-code http content.
/// </summary>
[PublicAPI]
public class BlockCodeContent : HttpContent
{
    private readonly IBlockCodeSerializer _serializer;
    private readonly Type _type;
    private readonly object _value;

    /// <summary>
    ///     The block-code http content.
    /// </summary>
    /// <param name="value">The value to be serialized.</param>
    /// <param name="type">The type of the value.</param>
    /// <param name="serializer">The serializer to use.</param>
    public BlockCodeContent(object value, Type type, IBlockCodeSerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(serializer);
        ArgumentNullException.ThrowIfNull(type);
        _value = value;
        _type = type;
        _serializer = serializer;
    }

    /// <summary>
    ///     Creates the new instance of <see cref="BlockCodeContent" />.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="type">The type.</param>
    /// <param name="serializer">The serializer.</param>
    /// <returns>The new instance of <see cref="BlockCodeContent" />.</returns>
    public static BlockCodeContent Create(object value, Type type, IBlockCodeSerializer? serializer = null)
    {
        return new BlockCodeContent(value, type, serializer ?? BlockCodeSerializer.Instance);
    }

    /// <inheritdoc />
    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
    {
        _serializer.Serialize(stream, _type, _value);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    protected override bool TryComputeLength(out long length)
    {
        length = -1;
        return false;
    }
}

/// <summary>
///     The block-code http content for a specific type.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
/// <param name="value">The value to be serialized.</param>
/// <param name="serializer">The serializer to use.</param>
[PublicAPI]
public class BlockCodeContent<T>(T value, IBlockCodeSerializer serializer)
    : BlockCodeContent(value, typeof(T), serializer) where T : notnull
{
    /// <summary>
    ///     Creates the new instance of <see cref="BlockCodeContent{T}" />.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="serializer">The serializer.</param>
    /// <returns>The new instance of <see cref="BlockCodeContent{T}" />.</returns>
    /// <remarks>
    ///     The <paramref name="serializer" /> parameter is optional and defaults to a new instance of
    ///     <see cref="BlockCodeSerializer" />.
    /// </remarks>
    public static BlockCodeContent<T> Create(T value, IBlockCodeSerializer? serializer = null)
    {
        return new BlockCodeContent<T>(value, serializer ?? BlockCodeSerializer.Instance);
    }
}