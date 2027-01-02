using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Types.DataBlocks;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.DataReceiver.BoundedContext.Requests;

/// <summary>
///     The data-receive request body.
/// </summary>
[PublicAPI]
public sealed record DataReceiveRequest
{
    /// <summary>
    ///     The data block.
    /// </summary>
    [BlockCodePropertyName("Dat")]
    [System.Diagnostics.CodeAnalysis.NotNull]
    public DataBlock? Data { get; init; }

    /// <summary>
    ///     The battery block.
    /// </summary>
    [BlockCodePropertyName("Bat")]
    public BatteryBlock? Battery { get; init; }

    /// <summary>
    ///     The metadata block.
    /// </summary>
    [BlockCodePropertyName("Met")]
    public MetadataBlock? Metadata { get; init; }
}

/// <summary>
///     The data block.
/// </summary>
[PublicAPI]
public sealed record DataBlock : BlockCodeDataBlockBase
{
    /// <summary>
    ///     The values.
    /// </summary>
    [BlockCodePropertyName("Val")]
    public BlockCodeNumber Values { get; init; }
}

/// <summary>
///     The battery block.
/// </summary>
[PublicAPI]
public sealed record BatteryBlock : BlockCodeDataBlockBase
{
    /// <summary>
    ///     The battery values.
    /// </summary>
    [BlockCodePropertyName("Val")]
    public BlockCodeNumber Values { get; init; }
}