using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;

namespace SmartHome.BlockCode.Types.Values;

/// <summary>
///     The block-code string.
/// </summary>
[PublicAPI]
public readonly struct BlockCodeString : IBlockCodeValue, IEquatable<BlockCodeString>
{
    private readonly byte[]? _vals = null;

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeString" />.
    /// </summary>
    public BlockCodeString()
    { }

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeString" />.
    /// </summary>
    public BlockCodeString(string val)
    {
        _vals = BlockCodeCulture.Encoding.GetBytes(val);
    }

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeString" />.
    /// </summary>
    public BlockCodeString(byte[] vals)
    {
        _vals = vals;
    }

    /// <inheritdoc />
    public string GetValue => _vals != null
        ? BlockCodeCulture.Encoding.GetString(_vals)
        : BlockCodeCulture.Null;

    /// <inheritdoc />
    public bool Equals(BlockCodeString other)
    {
        return _vals.SequenceEqual(other._vals);
    }

    /// <inheritdoc />
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        if (obj is BlockCodeString other)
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
    ///     Gets the default value of <see cref="BlockCodeString" />.
    /// </summary>
    public static BlockCodeString Default => new();

    /// <summary>
    ///     Casts the <paramref name="obj" /> to <see cref="string" />.
    /// </summary>
    public static implicit operator string(BlockCodeString obj)
    {
        return obj.GetValue;
    }

    /// <summary>
    ///     Casts the <paramref name="val" /> to <see cref="BlockCodeString" />.
    /// </summary>
    public static implicit operator BlockCodeString(byte[]? val)
    {
        return val == null ? Default : new BlockCodeString(val);
    }

    /// <summary>
    ///     Casts the <paramref name="val" /> to <see cref="BlockCodeString" />.
    /// </summary>
    public static implicit operator BlockCodeString(string? val)
    {
        return val == null ? Default : new BlockCodeString(val);
    }

    /// <summary>
    ///     Checks the equality of <paramref name="x" /> and <paramref name="y" />.
    /// </summary>
    /// <returns>true if parameters are equal; otherwise false.</returns>
    public static bool operator ==(BlockCodeString x, BlockCodeString y)
    {
        return x.Equals(y);
    }

    /// <summary>
    ///     Checks the equality of <paramref name="x" /> and <paramref name="y" />.
    /// </summary>
    /// <returns>true if parameters are not equal; otherwise false.</returns>
    public static bool operator !=(BlockCodeString x, BlockCodeString y)
    {
        return !(x == y);
    }
}