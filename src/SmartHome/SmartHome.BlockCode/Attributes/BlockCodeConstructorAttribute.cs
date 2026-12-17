using JetBrains.Annotations;

namespace SmartHome.BlockCode.Attributes;

/// <summary>
///     The code-block constructor attribute.
/// </summary>
/// <remarks>Indicates that this constructor should be used for (de)serialization.</remarks>
[PublicAPI]
[AttributeUsage(AttributeTargets.Constructor)]
public sealed class BlockCodeConstructorAttribute : BlockCodeAttribute;