using JetBrains.Annotations;
using SmartHome.BlockCode.Exception;

namespace SmartHome.BlockCode.Parsing.StreamsProcessing;

/// <summary>
///     The block-code stream processor exception.
/// </summary>
/// <param name="message">The message.</param>
[PublicAPI]
public sealed class BlockCodeStreamProcessorException(string message) : BlockCodeException(message);