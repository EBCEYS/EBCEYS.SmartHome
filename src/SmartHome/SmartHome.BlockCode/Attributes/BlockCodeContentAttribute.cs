using JetBrains.Annotations;

namespace SmartHome.BlockCode.Attributes;

/// <summary>
///     The base class for code-blocks content attribute.
/// </summary>
[PublicAPI]
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Class | AttributeTargets.Struct)]
public abstract class BlockCodeContentAttribute : BlockCodeAttribute;