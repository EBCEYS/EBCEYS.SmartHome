using System.Diagnostics.CodeAnalysis;
using System.Text;
using SmartHome.BlockCode.Exception;
using SmartHome.BlockCode.Types;
using SmartHome.BlockCode.Types.DataBlocks;

namespace SmartHome.BlockCode.Parsing.ParsingFactories;

internal class DataBlockFactory(BlockCodeSerializerOptions opts)
{
    private const byte SpaceB = (byte)' ';
    private const byte StartBlockB = (byte)'[';
    private const byte EndBlockB = (byte)']';
    private const byte EqualByte = (byte)'=';
    private const byte LineSeparator = BlockCodeCulture.LineSeparatorB;

    private static Encoding Encoding => BlockCodeCulture.Encoding;

    public ReadOnlySpan<byte> Create<T>(string name, T value) where T : BlockCodeDataBlockBase
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        using var ms = new MemoryStream(BlockCodeCulture.MaxLineLength);
        ms.WriteByte(StartBlockB);
        var nameBytes = Encoding.GetBytes(FormatStringBefore(name));
        ms.Write(nameBytes);
        var headers = value.DataBlockHeaders ?? [];
        if (headers.Count > 0)
        {
            foreach (var header in headers)
            {
                ms.WriteByte(SpaceB);
                ms.WriteByte(FormatCharBefore(header.Key));
                ms.WriteByte(EqualByte);
                ms.WriteByte(FormatCharBefore(header.Value));
            }
        }

        ms.WriteByte(EndBlockB);
        ms.WriteByte(LineSeparator);
        if (opts.WriteIntended)
        {
            ms.WriteByte(BlockCodeCulture.NewLineB);
        }

        return ms.ToArray();
    }

    public bool TryGetDataBlock(ReadOnlySpan<byte> bytes, [NotNullWhen(true)] out string? name,
        [NotNullWhen(true)] out DataBlockHeaders? value)
    {
        (name, value) = GetDatablockData(bytes);
        if (name.Length != 0)
        {
            return true;
        }

        name = null;
        value = null;
        return false;
    }

    private (string name, DataBlockHeaders headers) GetDatablockData(ReadOnlySpan<byte> bytes)
    {
        var trimmed = bytes.Trim([SpaceB, LineSeparator, BlockCodeCulture.NewLineB]);

        using var builder = new DataBlockBuilder(trimmed.Length);
        for (var i = 0; i < trimmed.Length; i++)
        {
            var b = trimmed[i];
            if ((i == 0 && b is not StartBlockB) ||
                (i == trimmed.Length - 1 && b is not EndBlockB))
            {
                return (string.Empty, new DataBlockHeaders());
            }

            builder.Append(b);
        }

        byte[] name;
        KeyValuePair<byte, byte>[] headers;
        try
        {
            (name, headers) = builder.Build();
        }
        catch (InvalidOperationException)
        {
            Throw(bytes);
        }

        if (name.Length == 0)
        {
            Throw(bytes);
        }

        return (FormatStringBefore(Encoding.GetString(name)),
            new DataBlockHeaders(headers
                .Select(x => new KeyValuePair<DataBlockHeaderKey, DataBlockHeaderValue>(x.Key, x.Value))
                .ToArray()));

        void Throw(ReadOnlySpan<byte> readOnlySpan)
        {
            throw new BlockCodeSerializerException(
                $"The line is not valid data-block line! Line: {Encoding.GetString(readOnlySpan)}");
        }
    }

    private string FormatStringBefore(string value)
    {
        var trimmed = value.Trim();
        return opts.Case switch
        {
            EBlockCodeCase.Lower => trimmed.ToLowerInvariant(),
            EBlockCodeCase.Upper => trimmed.ToUpperInvariant(),
            _ => trimmed
        };
    }

    private byte FormatCharBefore(char value)
    {
        return opts.Case switch
        {
            EBlockCodeCase.Lower => (byte)char.ToLowerInvariant(value),
            EBlockCodeCase.Upper => (byte)char.ToUpperInvariant(value),
            _ => (byte)value
        };
    }

    private class DataBlockBuilder(int maxLength) : IDisposable
    {
        private readonly MemoryStream _headers = new(maxLength);
        private readonly MemoryStream _name = new(maxLength);
        public EMode Mode { get; private set; } = EMode.Name;

        public void Dispose()
        {
            _name.Dispose();
            _headers.Dispose();
        }

        public void Append(byte b)
        {
            if (_name.Length != 0 && b is SpaceB)
            {
                Mode = EMode.Headers;
            }

            if (b is SpaceB or StartBlockB or EndBlockB or BlockCodeCulture.NewLineB)
            {
                return;
            }

            switch (Mode)
            {
                case EMode.Name:
                    _name.WriteByte(b);
                    break;
                case EMode.Headers:
                default:
                    if (b is EqualByte)
                    {
                        return;
                    }

                    _headers.WriteByte(b);
                    break;
            }
        }

        public (byte[] name, KeyValuePair<byte, byte>[] headers) Build()
        {
            var name = _name.ToArray();
            var headers = FormatHeaders().ToArray();

            return (name, headers);

            IEnumerable<KeyValuePair<byte, byte>> FormatHeaders()
            {
                var bytes = _headers.ToArray();
                if (_headers.Length % 2 != 0)
                {
                    throw new InvalidOperationException("Incorrect headers");
                }

                for (var i = 1; i < bytes.Length; i += 2)
                {
                    yield return new KeyValuePair<byte, byte>(bytes[i - 1], bytes[i]);
                }
            }
        }
    }

    private enum EMode
    {
        Name,
        Headers
    }
}