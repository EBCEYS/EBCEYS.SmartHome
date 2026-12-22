using JetBrains.Annotations;
using SmartHome.BlockCode.Parsing.Parser;

namespace SmartHome.BlockCode.Exception;

/// <summary>
///     The block-code serializer exception.
/// </summary>
[PublicAPI]
public class BlockCodeSerializerException : BlockCodeException
{
    private readonly BlockCodeValidationResult[]? _validationResults;

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeSerializerException" />.
    /// </summary>
    /// <param name="validationResults">The validation results.</param>
    /// <param name="inner">The inner exception.</param>
    public BlockCodeSerializerException(BlockCodeValidationResult[]? validationResults = null,
        System.Exception? inner = null) : base(GetMessage(validationResults), inner)
    {
        _validationResults = validationResults;
    }

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeSerializerException" />.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="validationResults">The validation results.</param>
    /// <param name="inner">The inner exception.</param>
    public BlockCodeSerializerException(string? message, BlockCodeValidationResult[]? validationResults = null,
        System.Exception? inner = null) : base(message, inner)
    {
        _validationResults = validationResults;
    }

    private static string? GetMessage(BlockCodeValidationResult[]? validationResults)
    {
        return validationResults?.Length > 0
            ? string.Join(Environment.NewLine, validationResults.Select(r => r.ToString()))
            : null;
    }
}