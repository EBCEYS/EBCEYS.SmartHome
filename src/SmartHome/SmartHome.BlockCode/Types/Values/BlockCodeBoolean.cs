using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;

namespace SmartHome.BlockCode.Types.Values;

/// <summary>
///     The block-code boolean.
/// </summary>
[PublicAPI]
public readonly struct BlockCodeBoolean : IBlockCodeValue, IEquatable<BlockCodeBoolean>
{
    private readonly bool?[]? _vals = null;

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeBoolean" />.
    /// </summary>
    public BlockCodeBoolean()
    { }

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeBoolean" />.
    /// </summary>
    public BlockCodeBoolean(bool val)
    {
        _vals = [val];
    }

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeBoolean" />.
    /// </summary>
    public BlockCodeBoolean(bool[] vals)
    {
        _vals = [.. vals.Select(x => (bool?)x)];
    }

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeBoolean" />.
    /// </summary>
    public BlockCodeBoolean(bool?[] vals)
    {
        _vals = vals;
    }

    /// <inheritdoc />
    public string GetValue
        => _vals != null ? string.Join(BlockCodeCulture.ArraySeparator, _vals.Select(Format)) : BlockCodeCulture.Null;

    private static char Format(bool? val)
    {
        return val != null
            ? val.Value ? 't' : 'f'
            : BlockCodeCulture.NullC;
    }

    /// <inheritdoc />
    public bool Equals(BlockCodeBoolean other)
    {
        return GetValue.Equals(other.GetValue, StringComparison.InvariantCultureIgnoreCase);
    }

    /// <inheritdoc />
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        if (obj is BlockCodeBoolean other)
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
    ///     Gets the default value of <see cref="BlockCodeBoolean" />.
    /// </summary>
    public static BlockCodeBoolean Default => new();

    /// <summary>
    ///     Casts the <paramref name="obj" /> to <see cref="string" />.
    /// </summary>
    public static implicit operator string(BlockCodeBoolean obj)
    {
        return obj.GetValue;
    }

    /// <summary>
    ///     Casts the <paramref name="val" /> to <see cref="BlockCodeBoolean" />.
    /// </summary>
    public static implicit operator BlockCodeBoolean(bool[]? val)
    {
        return val == null ? Default : new BlockCodeBoolean(val);
    }

    /// <summary>
    ///     Casts the <paramref name="val" /> to <see cref="BlockCodeBoolean" />.
    /// </summary>
    public static implicit operator BlockCodeBoolean(bool? val)
    {
        return val == null ? Default : new BlockCodeBoolean(val.Value);
    }

    /// <summary>
    ///     Checks the equality of <paramref name="x" /> and <paramref name="y" />.
    /// </summary>
    /// <returns>true if parameters are equal; otherwise false.</returns>
    public static bool operator ==(BlockCodeBoolean x, BlockCodeBoolean y)
    {
        return x.Equals(y);
    }

    /// <summary>
    ///     Checks the equality of <paramref name="x" /> and <paramref name="y" />.
    /// </summary>
    /// <returns>true if parameters are not equal; otherwise false.</returns>
    public static bool operator !=(BlockCodeBoolean x, BlockCodeBoolean y)
    {
        return !(x == y);
    }
}