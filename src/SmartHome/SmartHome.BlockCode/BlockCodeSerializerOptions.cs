using JetBrains.Annotations;
using SmartHome.BlockCode.Parsing;

namespace SmartHome.BlockCode;

/// <summary>
///     The block-code serializer options.
/// </summary>
/// <param name="ParserOptions">The optional <see cref="IBlockCodeParser" /> options.</param>
[PublicAPI]
public sealed record BlockCodeSerializerOptions(BlockCodeParserOptions? ParserOptions = null)
{
    /// <summary>
    ///     The maximal validation criticality.
    /// </summary>
    /// <remarks>The exception will be thrown if validation errors with specified level will be caught.</remarks>
    public EBlockCodeValidationCrit MaxValidationCriticality { get; init; } = EBlockCodeValidationCrit.Normal;

    /// <summary>
    ///     The block code parser.
    /// </summary>
    public IBlockCodeParser Parser { get; init; } = new BlockCodeParser(ParserOptions ?? new BlockCodeParserOptions());

    /// <summary>
    ///     Indicates that serialized value should be written intended.
    /// </summary>
    public bool WriteIntended { get; init; }

    /// <summary>
    ///     The serialization case.
    /// </summary>
    public EBlockCodeCase Case { get; init; } = EBlockCodeCase.Original;
}