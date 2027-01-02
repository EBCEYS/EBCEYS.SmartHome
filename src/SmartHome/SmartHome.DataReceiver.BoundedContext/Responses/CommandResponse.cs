using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Types.DataBlocks;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.DataReceiver.BoundedContext.Responses;

/// <summary>
///     The command response base.
/// </summary>
[PublicAPI]
public abstract record CommandResponse<TOptions> where TOptions : BlockCodeDataBlockBase
{
    /// <summary>
    ///     The command block.
    /// </summary>
    [BlockCodePropertyName("Val")]
    public required CommandBlock Command { get; init; }

    /// <summary>
    ///     The options block.
    /// </summary>
    [BlockCodePropertyName("Opt")]
    public required TOptions Options { get; init; }

    /// <summary>
    ///     The metadata block.
    /// </summary>
    [BlockCodePropertyName("Met")]
    public MetadataBlock? Metadata { get; init; }
}

/// <summary>
///     The command block.
/// </summary>
[PublicAPI]
public record CommandBlock : BlockCodeDataBlockBase
{
    /// <summary>
    ///     The command code.
    /// </summary>
    [BlockCodePropertyName("Cod")]
    public BlockCodeBit Code { get; init; }
}