using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Types.DataBlocks;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.DataReceiver.BoundedContext;

/// <summary>
///     The metadata block.
/// </summary>
[PublicAPI]
public sealed record MetadataBlock : BlockCodeDataBlockBase
{
    /// <summary>
    ///     The description.
    /// </summary>
    [BlockCodePropertyName("Dsc")]
    public BlockCodeBytes? Description { get; init; }
}