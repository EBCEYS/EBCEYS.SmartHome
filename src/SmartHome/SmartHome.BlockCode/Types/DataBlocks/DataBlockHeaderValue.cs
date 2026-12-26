using JetBrains.Annotations;

namespace SmartHome.BlockCode.Types.DataBlocks;

/// <summary>
///     The data-block header value.
/// </summary>
[PublicAPI]
public readonly struct DataBlockHeaderValue : IEquatable<DataBlockHeaderValue>, IEquatable<char>
{
    private readonly char _value;

    /// <summary>
    ///     Initiates the new instance of <see cref="DataBlockHeaderKey" /> with specified <paramref name="value" />.
    /// </summary>
    /// <param name="value">The key to initialize the new instance with.</param>
    /// <exception cref="InvalidOperationException">The key must be an ASCII letter.</exception>
    public DataBlockHeaderValue(char value)
    {
        if (!char.IsAsciiLetter(value))
        {
            throw new InvalidOperationException("The value must be an ASCII letter.");
        }

        _value = value;
    }

    /// <summary>
    ///     Casts the <paramref name="value" /> to <see cref="char" />.
    /// </summary>
    /// <param name="value">The key to cast.</param>
    /// <returns>The char represented <paramref name="value" />.</returns>
    public static implicit operator char(DataBlockHeaderValue value)
    {
        return value._value;
    }

    /// <summary>
    ///     Casts the <paramref name="value" /> to <see cref="DataBlockHeaderValue" />.
    /// </summary>
    /// <param name="value">The key to cast.</param>
    /// <returns>The new instance of <see cref="DataBlockHeaders" />.</returns>
    public static implicit operator DataBlockHeaderValue(char value)
    {
        return new DataBlockHeaderValue(value);
    }

    /// <summary>
    ///     Casts the <paramref name="value" /> to <see cref="DataBlockHeaderValue" />.
    /// </summary>
    /// <param name="value">The key to cast.</param>
    /// <returns>The new instance of <see cref="DataBlockHeaders" />.</returns>
    public static implicit operator DataBlockHeaderValue(byte value)
    {
        return new DataBlockHeaderValue((char)value);
    }

    /// <inheritdoc />
    public bool Equals(DataBlockHeaderValue other)
    {
        return char.ToLowerInvariant(_value) == char.ToLowerInvariant(other._value);
    }

    /// <inheritdoc />
    public bool Equals(char other)
    {
        return char.ToLowerInvariant(_value) == char.ToLowerInvariant(other);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return obj is DataBlockHeaderValue other && Equals(other);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return char.ToLowerInvariant(_value).GetHashCode();
    }

    /// <summary>
    ///     Checks the equality of two <see cref="DataBlockHeaderValue" /> instances.
    /// </summary>
    public static bool operator ==(DataBlockHeaderValue left, DataBlockHeaderValue right)
    {
        return left.Equals(right);
    }

    /// <summary>
    ///     Checks the equality of two <see cref="DataBlockHeaderValue" /> instances.
    /// </summary>
    public static bool operator !=(DataBlockHeaderValue left, DataBlockHeaderValue right)
    {
        return !(left == right);
    }
}