using JetBrains.Annotations;
using SmartHome.BlockCode.Types;

namespace SmartHome.BlockCode.Parsing.StreamsProcessing;

/// <summary>
///     The default block-code stream processor.
/// </summary>
[PublicAPI]
public sealed class BlockCodeStreamProcessor : IBlockCodeStreamProcessor
{
    private const byte LinesSeparator = BlockCodeCulture.LineSeparatorB;
    private const ushort MaxLength = BlockCodeCulture.MaxLineLength;

    /// <inheritdoc />
    public void WriteToken(Stream target, ReadOnlySpan<byte> bytes)
    {
        target.Write(bytes);
    }

    /// <inheritdoc />
    public long TryReadToken(Stream source, out byte[] token)
    {
        using var res = new MemoryStream(MaxLength);
        long position;
        var buffer = new byte[1];
        while ((position = source.Read(buffer, 0, 1)) == buffer.Length)
        {
            if (res.Length >= MaxLength)
            {
                throw new BlockCodeStreamProcessorException(
                    $"Error on reading block-code token on position: {position}. Line out of max length (MaxLength: {MaxLength}).");
            }

            var read = buffer[0];
            res.WriteByte(read);
            if (read == LinesSeparator)
            {
                break;
            }
        }

        token = res.ToArray();
        return position;
    }
}