using JetBrains.Annotations;
using SmartHome.BlockCode.Parsing;
using SmartHome.BlockCode.Types.Converters;
using SmartHome.BlockCode.Types.Initializer;

namespace SmartHome.BlockCode;

/// <summary>
///     The block-code serializer options.
/// </summary>
[PublicAPI]
public sealed record BlockCodeSerializerOptions
{
    /// <summary>
    ///     The block-code serializer options.
    /// </summary>
    /// <param name="parserOptions">The optional <see cref="IBlockCodeParser" /> options.</param>
    /// <param name="converterOptions">The optional <see cref="IBlockCodeConverter" /> options.</param>
    public BlockCodeSerializerOptions(BlockCodeParserOptions? parserOptions = null,
        BlockCodeConverterOptions? converterOptions = null)
    {
        ParserOptions = parserOptions;
        ConverterOptions = converterOptions;
        Parser = new BlockCodeParser(ParserOptions ?? new BlockCodeParserOptions());
        Converter = new BlockCodeConverter(ConverterOptions ?? new BlockCodeConverterOptions());
    }

    /// <summary>
    ///     The optional <see cref="IBlockCodeParser" /> options.
    /// </summary>
    public BlockCodeParserOptions? ParserOptions { get; init; }

    /// <summary>
    ///     The optional <see cref="IBlockCodeConverter" /> options.
    /// </summary>
    public BlockCodeConverterOptions? ConverterOptions { get; init; }

    /// <summary>
    ///     The maximal validation criticality.
    /// </summary>
    /// <remarks>The exception will be thrown if validation errors with specified level will be caught.</remarks>
    public EBlockCodeValidationCrit MaxValidationCriticality { get; init; } = EBlockCodeValidationCrit.Normal;

    /// <summary>
    ///     The instance initializer. Will be used on deserializing.
    /// </summary>
    public IBlockCodeInstanceInitializer InstanceInitializer { get; init; } = new BlockCodeInstanceInitializer();

    /// <summary>
    ///     The block code parser.
    /// </summary>
    public IBlockCodeParser Parser { get; init; }

    /// <summary>
    ///     The values' converter.
    /// </summary>
    public IBlockCodeConverter Converter { get; init; }

    /// <summary>
    ///     Indicates that serialized value should be written intended.
    /// </summary>
    public bool WriteIntended { get; init; }

    /// <summary>
    ///     The serialization case.
    /// </summary>
    public EBlockCodeCase Case { get; init; } = EBlockCodeCase.Original;
}