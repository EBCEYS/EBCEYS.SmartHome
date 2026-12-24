using System.Diagnostics.CodeAnalysis;
using System.Text;
using SmartHome.BlockCode.Exception;
using SmartHome.BlockCode.Types;

namespace SmartHome.BlockCode.Parsing.ParsingFactories;

internal class ValueBlockFactory(BlockCodeSerializerOptions opts)
{
    private const byte StartDb = (byte)'[';
    private const byte EndDb = (byte)']';
    private const byte Space = (byte)' ';
    private const byte EqualByte = (byte)'=';
    private const byte LineSeparator = BlockCodeCulture.LineSeparatorB;
    private static Encoding Encoding => BlockCodeCulture.Encoding;

    public ReadOnlySpan<byte> Create(string name, string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        using var ms = new MemoryStream(BlockCodeCulture.MaxLineLength);
        var nameBytes = Encoding.GetBytes(FormatStringBefore(name));
        ms.Write(nameBytes);
        ms.WriteByte(EqualByte);
        var valueBytes = Encoding.GetBytes(value);
        ms.Write(valueBytes);
        ms.WriteByte(LineSeparator);
        if (opts.WriteIntended)
        {
            ms.WriteByte(BlockCodeCulture.NewLineB);
        }

        return ms.ToArray();
    }

    public bool TryGetValueBlock(ReadOnlySpan<byte> bytes, [NotNullWhen(true)] out string? name,
        [NotNullWhen(true)] out string? value)
    {
        (name, value) = GetValueData(bytes);
        if (name.Length != 0)
        {
            return true;
        }

        name = value = null;
        return false;
    }

    private (string name, string value) GetValueData(ReadOnlySpan<byte> bytes)
    {
        var trimmed = bytes.Trim([BlockCodeCulture.NewLineB, LineSeparator]);

        using var buffer = new ValueBlockBuilder(trimmed.Length);
        foreach (var b in trimmed)
        {
            if (b is StartDb or EndDb)
            {
                return (string.Empty, string.Empty);
            }

            if ((b == EqualByte && buffer.Mode is EMode.Value) || b == LineSeparator)
            {
                Throw(bytes);
            }

            buffer.Append(b);
        }

        var (name, value) = buffer.Build();

        if (name.Length == 0 || buffer.Mode is EMode.Name)
        {
            Throw(bytes);
        }

        return (FormatStringBefore(Encoding.GetString(name)), Encoding.GetString(value));

        void Throw(ReadOnlySpan<byte> b)
        {
            throw new BlockCodeSerializerException(
                $"The line is not valid block-code line! Line: {Encoding.GetString(b)}");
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

    private class ValueBlockBuilder(int maxLength) : IDisposable
    {
        private readonly MemoryStream _name = new(maxLength);
        private readonly MemoryStream _value = new(maxLength);
        public EMode Mode { get; private set; } = EMode.Name;

        public void Dispose()
        {
            _name.Dispose();
            _value.Dispose();
        }

        public void Append(byte b)
        {
            if (Mode == EMode.Name && b is Space or BlockCodeCulture.NewLineB)
            {
                return;
            }

            switch (b)
            {
                case LineSeparator:
                    Mode = EMode.Stop;
                    return;
                case EqualByte:
                    Mode = EMode.Value;
                    return;
                default:
                    switch (Mode)
                    {
                        case EMode.Name:
                            _name.WriteByte(b);
                            break;
                        case EMode.Value:
                            _value.WriteByte(b);
                            break;
                        case EMode.Stop:
                        default:
                            break;
                    }

                    break;
            }
        }

        public (byte[] Name, byte[] Value) Build()
        {
            return (_name.ToArray(), _value.ToArray());
        }
    }

    private enum EMode
    {
        Name,
        Value,
        Stop
    }
}