using JetBrains.Annotations;

namespace SmartHome.BlockCode.Types.DataBlocks;

/// <summary>
///     The data-block header key.
/// </summary>
[PublicAPI]
public readonly struct DataBlockHeaderKey : IEquatable<DataBlockHeaderKey>, IEquatable<char>
{
    private readonly char _key;

    /// <summary>
    ///     Initiates the new instance of <see cref="DataBlockHeaderKey" /> with specified <paramref name="key" />.
    /// </summary>
    /// <param name="key">The key to initialize the new instance with.</param>
    /// <exception cref="InvalidOperationException">The key must be an ASCII letter.</exception>
    public DataBlockHeaderKey(char key)
    {
        if (!char.IsAsciiLetter(key))
        {
            throw new InvalidOperationException($"The key '{key}' must be an ASCII letter.");
        }

        _key = key;
    }

    /// <summary>
    ///     Casts the <paramref name="key" /> to <see cref="char" />.
    /// </summary>
    /// <param name="key">The key to cast.</param>
    /// <returns>The char represented <paramref name="key" />.</returns>
    public static implicit operator char(DataBlockHeaderKey key)
    {
        return key._key;
    }

    /// <summary>
    ///     Casts the <paramref name="key" /> to <see cref="DataBlockHeaderKey" />.
    /// </summary>
    /// <param name="key">The key to cast.</param>
    /// <returns>The new instance of <see cref="DataBlockHeaders" />.</returns>
    public static implicit operator DataBlockHeaderKey(char key)
    {
        return new DataBlockHeaderKey(key);
    }

    /// <summary>
    ///     Casts the <paramref name="key" /> to <see cref="DataBlockHeaderKey" />.
    /// </summary>
    /// <param name="key">The key to cast.</param>
    /// <returns>The new instance of <see cref="DataBlockHeaders" />.</returns>
    public static implicit operator DataBlockHeaderKey(byte key)
    {
        return new DataBlockHeaderKey((char)key);
    }

    /// <inheritdoc />
    public bool Equals(DataBlockHeaderKey other)
    {
        return char.ToLowerInvariant(_key) == char.ToLowerInvariant(other._key);
    }

    /// <inheritdoc />
    public bool Equals(char other)
    {
        return char.ToLowerInvariant(_key) == char.ToLowerInvariant(other);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return obj is DataBlockHeaderKey other && Equals(other);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return char.ToLowerInvariant(_key).GetHashCode();
    }

    /// <summary>
    ///     Checks the equality of two <see cref="DataBlockHeaderKey" /> instances.
    /// </summary>
    public static bool operator ==(DataBlockHeaderKey left, DataBlockHeaderKey right)
    {
        return left.Equals(right);
    }

    /// <summary>
    ///     Checks the equality of two <see cref="DataBlockHeaderKey" /> instances.
    /// </summary>
    public static bool operator !=(DataBlockHeaderKey left, DataBlockHeaderKey right)
    {
        return !(left == right);
    }
}