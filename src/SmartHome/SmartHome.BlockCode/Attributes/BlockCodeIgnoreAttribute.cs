using JetBrains.Annotations;

namespace SmartHome.BlockCode.Attributes;

/// <summary>
///     Indicates that property should be ignored while object serialization.
/// </summary>
/// <remarks>Indicates that this property should be ignored by serialization.</remarks>
[PublicAPI]
[AttributeUsage(AttributeTargets.Property)]
public sealed class BlockCodeIgnoreAttribute : BlockCodeAttribute;