using JetBrains.Annotations;

namespace SmartHome.BlockCode.Parsing.Parser;

/// <summary>
///     The block code validator options.
/// </summary>
[PublicAPI]
public record BlockCodeParserOptions
{
    /// <summary>
    ///     Indicates that validator should use cache.
    /// </summary>
    public bool UseCache { get; init; } = true;
}