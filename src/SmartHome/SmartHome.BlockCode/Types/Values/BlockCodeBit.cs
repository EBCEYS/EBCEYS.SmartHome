using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;
using SmartHome.BlockCode.Types.Extensions;

namespace SmartHome.BlockCode.Types.Values;

/// <summary>
///     The block-code bit.
/// </summary>
[PublicAPI]
public readonly struct BlockCodeBit : IBlockCodeValue, IEquatable<BlockCodeBit>
{
    private readonly ulong?[]? _val = null;

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeBit" />.
    /// </summary>
    public BlockCodeBit(params ulong?[]? val)
    {
        _val = val;
    }

    /// <inheritdoc />
    public string GetValue => _val == null
        ? BlockCodeCulture.Null
        : string.Join(',', _val.Select(x => x?.ToString(BlockCodeCulture.Instance) ?? BlockCodeCulture.Null));

    /// <summary>
    ///     Formats the <paramref name="val" /> bits to <see cref="BlockCodeBit" />.
    /// </summary>
    /// <param name="val">The value.</param>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <returns>The new instance of <see cref="BlockCodeBit" />.</returns>
    public static BlockCodeBit FromEnum<TEnum>(TEnum val) where TEnum : struct, Enum
    {
        return new BlockCodeBit(Convert.ToUInt64(val));
    }

    /// <summary>
    ///     Casts the <see cref="BlockCodeBit" /> to <typeparamref name="TEnum" /> if it possible.
    /// </summary>
    /// <typeparam name="TEnum">The enum.</typeparam>
    /// <returns>The <typeparamref name="TEnum" /> instance if casting is possible; otherwise null.</returns>
    public TEnum?[]? ToEnum<TEnum>() where TEnum : struct, Enum
    {
        return _val?.Select(x => x.TryParseFlags<TEnum>(out var val) ? val : (TEnum?)null).ToArray();
    }


    /// <inheritdoc />
    public bool Equals(BlockCodeBit other)
    {
        return GetValue.Equals(other.GetValue, StringComparison.InvariantCultureIgnoreCase);
    }

    /// <inheritdoc />
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        if (obj is BlockCodeBit other)
        {
            return Equals(other);
        }

        return false;
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return _val?.GetHashCode() ?? 0;
    }

    /// <summary>
    ///     Gets the default value of <see cref="BlockCodeBit" />.
    /// </summary>
    public static BlockCodeBit Default => new();

    /// <summary>
    ///     Casts the <paramref name="obj" /> to <see cref="ulong" />.
    /// </summary>
    public static implicit operator ulong?[]?(BlockCodeBit obj)
    {
        return obj._val;
    }

    /// <summary>
    ///     Casts the <paramref name="val" /> to <see cref="BlockCodeBit" />.
    /// </summary>
    public static implicit operator BlockCodeBit(ulong? val)
    {
        return new BlockCodeBit(val);
    }

    /// <summary>
    ///     Casts the <paramref name="val" /> to <see cref="BlockCodeBit" />.
    /// </summary>
    public static implicit operator BlockCodeBit(ulong[] val)
    {
        return new BlockCodeBit(val.Select(x => (ulong?)x).ToArray());
    }

    /// <summary>
    ///     Casts the <paramref name="val" /> to <see cref="BlockCodeBit" />.
    /// </summary>
    public static implicit operator BlockCodeBit(byte? val)
    {
        return new BlockCodeBit(val);
    }

    /// <summary>
    ///     Casts the <paramref name="val" /> to <see cref="BlockCodeBit" />.
    /// </summary>
    public static implicit operator BlockCodeBit(byte[] val)
    {
        return new BlockCodeBit(val.Select(x => (ulong?)x).ToArray());
    }

    /// <summary>
    ///     Casts the <paramref name="val" /> to <see cref="BlockCodeBit" />.
    /// </summary>
    public static implicit operator BlockCodeBit(uint? val)
    {
        return new BlockCodeBit(val);
    }

    /// <summary>
    ///     Casts the <paramref name="val" /> to <see cref="BlockCodeBit" />.
    /// </summary>
    public static implicit operator BlockCodeBit(uint[] val)
    {
        return new BlockCodeBit(val.Select(x => (ulong?)x).ToArray());
    }

    /// <summary>
    ///     Checks the equality of <paramref name="x" /> and <paramref name="y" />.
    /// </summary>
    /// <returns>true if parameters are equal; otherwise false.</returns>
    public static bool operator ==(BlockCodeBit x, BlockCodeBit y)
    {
        return x.Equals(y);
    }

    /// <summary>
    ///     Checks the equality of <paramref name="x" /> and <paramref name="y" />.
    /// </summary>
    /// <returns>true if parameters are not equal; otherwise false.</returns>
    public static bool operator !=(BlockCodeBit x, BlockCodeBit y)
    {
        return !(x == y);
    }
}