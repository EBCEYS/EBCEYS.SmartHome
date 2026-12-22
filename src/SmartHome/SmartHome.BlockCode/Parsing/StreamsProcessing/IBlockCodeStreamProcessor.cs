using JetBrains.Annotations;

namespace SmartHome.BlockCode.Parsing.StreamsProcessing;

/// <summary>
///     The block-code stream processor interface.
/// </summary>
[PublicAPI]
public interface IBlockCodeStreamProcessor
{
    /// <summary>
    ///     Writes <paramref name="bytes" /> token to <paramref name="target" />.
    /// </summary>
    /// <param name="target">The target.</param>
    /// <param name="bytes">The bytes.</param>
    void WriteToken(Stream target, ReadOnlySpan<byte> bytes);

    /// <summary>
    ///     Tries to read block-code token.
    /// </summary>
    /// <param name="source">The source stream,</param>
    /// <param name="token">The read token.</param>
    /// <returns>Num of bytes read.</returns>
    long TryReadToken(Stream source, out byte[] token);
}