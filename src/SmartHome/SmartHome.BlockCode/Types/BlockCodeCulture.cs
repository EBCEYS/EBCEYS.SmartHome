using System.Globalization;
using System.Text;
using JetBrains.Annotations;

namespace SmartHome.BlockCode.Types;

/// <summary>
///     The block-code culture.
/// </summary>
[PublicAPI]
public sealed class BlockCodeCulture : IFormatProvider
{
    /// <summary>
    ///     The character uses for array elements separation.
    /// </summary>
    public const char ArraySeparator = ',';

    /// <summary>
    ///     The null symbol.
    /// </summary>
    public const string Null = "n";

    /// <summary>
    ///     The null symbol.
    /// </summary>
    public const char NullC = 'n';

    /// <summary>
    ///     The null symbol in upper case.
    /// </summary>
    public const char NullCUpper = 'N';

    /// <summary>
    ///     The code-block lines separator.
    /// </summary>
    public const char LineSeparator = ';';

    /// <summary>
    ///     The byte representation of <see cref="LineSeparator" />.
    /// </summary>
    public const byte LineSeparatorB = (byte)';';

    /// <summary>
    ///     The max line length.
    /// </summary>
    public const ushort MaxLineLength = ushort.MaxValue;

    /// <summary>
    ///     THe new line byte representation.
    /// </summary>
    public const byte NewLineB = (byte)'\n';

    private static readonly NumberFormatInfo FormatInfo = new()
    {
        CurrencyDecimalSeparator = ".",
        CurrencyGroupSeparator = ".",
        NaNSymbol = Null,
        NegativeInfinitySymbol = Null,
        PositiveInfinitySymbol = Null,
        NumberDecimalSeparator = ".",
        NumberGroupSeparator = ".",
        PercentDecimalSeparator = ".",
        PercentGroupSeparator = "."
    };

    private BlockCodeCulture()
    { }

    /// <summary>
    ///     Gets the new instance of <see cref="BlockCodeCulture" />.
    /// </summary>
    public static BlockCodeCulture Instance => new();

    /// <summary>
    ///     The default culture encoding.
    /// </summary>
    public static Encoding Encoding => Encoding.ASCII;

    /// <inheritdoc />
    public object? GetFormat(Type? formatType)
    {
        return FormatInfo.GetFormat(formatType);
    }

    /// <summary>
    ///     Indicates that specified character is a DataType header key.
    /// </summary>
    /// <param name="s">The symbol.</param>
    /// <returns>true if specified symbol is DataType header; otherwise false.</returns>
    public static bool IsNullSymbol(char? s)
    {
        return s is 'n' or 'N';
    }

    /// <summary>
    ///     Indicates that specified character is a DataType header key.
    /// </summary>
    /// <param name="s">The symbol.</param>
    /// <returns>true if specified symbol is DataType header; otherwise false.</returns>
    public static bool IsNullSymbol(string? s)
    {
        return s is "n" or "N";
    }
}