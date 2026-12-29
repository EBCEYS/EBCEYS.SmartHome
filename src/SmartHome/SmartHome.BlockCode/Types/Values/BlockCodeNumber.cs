using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;

namespace SmartHome.BlockCode.Types.Values;

/// <summary>
///     The block-code number.
/// </summary>
[PublicAPI]
[DebuggerDisplay("{GetValue}")]
public readonly struct BlockCodeNumber : IBlockCodeValue, IEquatable<BlockCodeNumber>
{
    private readonly double?[]? _vals;

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeNumber" />.
    /// </summary>
    public BlockCodeNumber()
    {
        _vals = null;
    }

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeNumber" />.
    /// </summary>
    /// <param name="vals">The values.</param>
    public BlockCodeNumber(double?[] vals)
    {
        _vals = vals;
    }

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeNumber" />.
    /// </summary>
    /// <param name="vals">The values.</param>
    public BlockCodeNumber(double[] vals)
    {
        _vals = [.. vals.Select(x => (double?)x)];
    }

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeNumber" />.
    /// </summary>
    /// <param name="val">The value.</param>
    public BlockCodeNumber(double val)
    {
        _vals = [val];
    }

    /// <inheritdoc />
    public string GetValue =>
        _vals != null
            ? string.Join(BlockCodeCulture.ArraySeparator,
                _vals.Select(x => x?.ToString(BlockCodeCulture.Instance) ?? BlockCodeCulture.Null).ToArray())
            : BlockCodeCulture.Null;

    /// <inheritdoc />
    public bool Equals(BlockCodeNumber other)
    {
        return GetValue.Equals(other.GetValue, StringComparison.InvariantCultureIgnoreCase);
    }

    /// <inheritdoc />
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        if (obj is BlockCodeNumber other)
        {
            return Equals(other);
        }

        return false;
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return _vals?.ToString()?.GetHashCode() ?? 0;
    }

    /// <summary>
    ///     Gets the default value of <see cref="BlockCodeNumber" />.
    /// </summary>
    public static BlockCodeNumber Default => new();

    /// <summary>
    ///     Casts the <paramref name="obj" /> to <see cref="double" /> nullable array.
    /// </summary>
    public static implicit operator double?[]?(BlockCodeNumber obj)
    {
        return obj._vals;
    }

    /// <summary>
    ///     Casts the <paramref name="val" /> to <see cref="BlockCodeNumber" />.
    /// </summary>
    public static implicit operator BlockCodeNumber(double?[]? val)
    {
        return val == null ? Default : new BlockCodeNumber(val);
    }

    /// <summary>
    ///     Casts the <paramref name="val" /> to <see cref="BlockCodeNumber" />.
    /// </summary>
    public static implicit operator BlockCodeNumber(double? val)
    {
        return val == null ? Default : new BlockCodeNumber(val.Value);
    }

    /// <summary>
    ///     Checks the equality of <paramref name="x" /> and <paramref name="y" />.
    /// </summary>
    /// <returns>true if parameters are equal; otherwise false.</returns>
    public static bool operator ==(BlockCodeNumber x, BlockCodeNumber y)
    {
        return x.Equals(y);
    }

    /// <summary>
    ///     Checks the equality of <paramref name="x" /> and <paramref name="y" />.
    /// </summary>
    /// <returns>true if parameters are not equal; otherwise false.</returns>
    public static bool operator !=(BlockCodeNumber x, BlockCodeNumber y)
    {
        return !(x == y);
    }
}