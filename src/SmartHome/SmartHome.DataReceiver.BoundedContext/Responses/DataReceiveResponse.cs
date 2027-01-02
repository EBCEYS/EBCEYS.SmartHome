using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Types.DataBlocks;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.DataReceiver.BoundedContext.Responses;

/// <summary>
///     The data-receive response.
/// </summary>
[PublicAPI]
public record DataReceiveResponse
{
    /// <summary>
    ///     The command-block.
    /// </summary>
    [BlockCodePropertyName("Com")]
    public required CommandExistBlock Command { get; init; }

    /// <summary>
    ///     The metadata.
    /// </summary>
    [BlockCodePropertyName("Met")]
    public MetadataBlock? Metadata { get; init; }
}

/// <summary>
///     The command block.
/// </summary>
[PublicAPI]
public record CommandExistBlock : BlockCodeDataBlockBase
{
    /// <summary>
    ///     The value. True if server got command for device; otherwise false.
    /// </summary>
    [BlockCodePropertyName("Val")]
    public BlockCodeBoolean Value { get; init; }
}