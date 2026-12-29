using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;

namespace SmartHome.BlockCode.Types.Values;

/// <summary>
///     The block-code bytes string.
/// </summary>
[PublicAPI]
public readonly struct BlockCodeBytes : IBlockCodeValue, IEquatable<BlockCodeBytes>
{
    private readonly byte[]? _vals = null;

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeBytes" />.
    /// </summary>
    public BlockCodeBytes()
    { }

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeBytes" />.
    /// </summary>
    public BlockCodeBytes(string val)
    {
        _vals = BlockCodeCulture.Encoding.GetBytes(val);
    }

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeBytes" />.
    /// </summary>
    public BlockCodeBytes(byte[] vals)
    {
        _vals = vals;
    }

    /// <inheritdoc />
    public string GetValue => _vals != null
        ? Convert.ToHexString(_vals)
        : BlockCodeCulture.Null;

    /// <inheritdoc />
    public bool Equals(BlockCodeBytes other)
    {
        return GetValue.Equals(other.GetValue, StringComparison.InvariantCultureIgnoreCase);
    }

    /// <inheritdoc />
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        if (obj is BlockCodeBytes other)
        {
            return Equals(other);
        }

        return false;
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return _vals?.GetHashCode() ?? 0;
    }

    /// <summary>
    ///     Gets the default value of <see cref="BlockCodeBytes" />.
    /// </summary>
    public static BlockCodeBytes Default => new();

    /// <summary>
    ///     Casts the <paramref name="obj" /> to <see cref="string" />.
    /// </summary>
    public static implicit operator string(BlockCodeBytes obj)
    {
        return obj.GetValue;
    }

    /// <summary>
    ///     Casts the <paramref name="val" /> to <see cref="BlockCodeBytes" />.
    /// </summary>
    public static implicit operator BlockCodeBytes(byte[]? val)
    {
        return val == null ? Default : new BlockCodeBytes(val);
    }

    /// <summary>
    ///     Casts the <paramref name="val" /> to <see cref="BlockCodeBytes" />.
    /// </summary>
    public static implicit operator BlockCodeBytes(string? val)
    {
        return val == null ? Default : new BlockCodeBytes(val);
    }

    /// <summary>
    ///     Checks the equality of <paramref name="x" /> and <paramref name="y" />.
    /// </summary>
    /// <returns>true if parameters are equal; otherwise false.</returns>
    public static bool operator ==(BlockCodeBytes x, BlockCodeBytes y)
    {
        return x.Equals(y);
    }

    /// <summary>
    ///     Checks the equality of <paramref name="x" /> and <paramref name="y" />.
    /// </summary>
    /// <returns>true if parameters are not equal; otherwise false.</returns>
    public static bool operator !=(BlockCodeBytes x, BlockCodeBytes y)
    {
        return !(x == y);
    }
}