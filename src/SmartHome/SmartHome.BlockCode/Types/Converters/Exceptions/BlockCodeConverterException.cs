using JetBrains.Annotations;
using SmartHome.BlockCode.Exception;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Types.Converters.Exceptions;

/// <summary>
///     The block-code converter exception.
/// </summary>
/// <param name="line">The line to be converted to <typeparamref name="T" />.</param>
/// <typeparam name="T">The type tried to convert.</typeparam>
[PublicAPI]
public class BlockCodeConverterException<T>(string? line)
    : BlockCodeException($"Line '{line ?? "NULL"}' can't be converted to '{typeof(T).FullName}'")
    where T : IBlockCodeValue
{
    /// <summary>
    ///     Throws the <see cref="BlockCodeConverterException{T}" /> if <paramref name="src" /> is null or white space.
    /// </summary>
    /// <param name="src">The source string.</param>
    /// <exception cref="BlockCodeConverterException{T}"></exception>
    public static void ThrowIfNullOrWhiteSpace(string? src)
    {
        if (string.IsNullOrWhiteSpace(src))
        {
            throw new BlockCodeConverterException<T>(src ?? "NULL");
        }
    }

    /// <summary>
    ///     Throws the <see cref="BlockCodeConverterException{T}" /> if <paramref name="src" /> is null.
    /// </summary>
    /// <param name="src">The source string.</param>
    /// <exception cref="BlockCodeConverterException{T}"></exception>
    public static void ThrowIfNull(string? src)
    {
        if (src is null)
        {
            throw new BlockCodeConverterException<T>("NULL");
        }
    }
}