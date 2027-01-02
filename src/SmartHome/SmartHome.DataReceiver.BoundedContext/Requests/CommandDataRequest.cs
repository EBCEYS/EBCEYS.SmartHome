using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Types.DataBlocks;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.DataReceiver.BoundedContext.Requests;

/// <summary>
///     The command-data request body.
/// </summary>
[PublicAPI]
public record CommandDataRequest
{
    /// <summary>
    ///     The command data.
    /// </summary>
    [BlockCodePropertyName("Com")]
    [System.Diagnostics.CodeAnalysis.NotNull]
    public CommandDataBlock? Command { get; init; }

    /// <summary>
    ///     The metadata block.
    /// </summary>
    [BlockCodePropertyName("Met")]
    public MetadataBlock? Metadata { get; init; }
}

/// <summary>
///     The command data block.
/// </summary>
[PublicAPI]
public record CommandDataBlock : BlockCodeDataBlockBase
{
    /// <summary>
    ///     The command code.
    /// </summary>
    [BlockCodePropertyName("Cod")]
    public BlockCodeBit Code { get; init; }

    /// <summary>
    ///     The command result.
    /// </summary>
    [BlockCodePropertyName("Res")]
    public BlockCodeBit Result { get; init; }

    /// <summary>
    ///     The error during command execution.
    /// </summary>
    [BlockCodePropertyName("Err")]
    public BlockCodeBit Error { get; init; }

    /// <summary>
    ///     The command execution data.
    /// </summary>
    [BlockCodePropertyName("Dat")]
    public BlockCodeBytes Data { get; init; }
}