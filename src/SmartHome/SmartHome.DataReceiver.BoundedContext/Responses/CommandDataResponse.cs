using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Types.DataBlocks;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.DataReceiver.BoundedContext.Responses;

/// <summary>
///     The command-data response.
/// </summary>
[PublicAPI]
public record CommandDataResponse
{
    /// <summary>
    ///     The command data block.
    /// </summary>
    [BlockCodePropertyName("Com")]
    public required CommandExecutionBlock Command { get; init; }
}

/// <summary>
///     The command execution block.
/// </summary>
[PublicAPI]
public record CommandExecutionBlock : BlockCodeDataBlockBase
{
    /// <summary>
    ///     The command code.
    /// </summary>
    [BlockCodePropertyName("Cod")]
    public BlockCodeBit Code { get; init; }

    /// <summary>
    ///     The command should be stopped indicator.
    /// </summary>
    [BlockCodePropertyName("Stp")]
    public BlockCodeBoolean Stop { get; init; }

    /// <summary>
    ///     The stop reason.
    /// </summary>
    [BlockCodePropertyName("Res")]
    public BlockCodeBit Reason { get; init; }
}