using JetBrains.Annotations;

namespace SmartHome.BlockCode.Attributes;

/// <summary>
///     The code-block property name attribute.
/// </summary>
/// <remarks>Indicates the property name for (de)serialization.</remarks>
[PublicAPI]
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class BlockCodePropertyNameAttribute : BlockCodeContentAttribute
{
    /// <summary>
    ///     The code-block property name attribute.
    /// </summary>
    /// <param name="name">The name will be used as key in (de)serialization.</param>
    /// <exception cref="ArgumentException">If <paramref name="name" /> is null or whitespace.</exception>
    public BlockCodePropertyNameAttribute(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    /// <summary>
    ///     The name will be used as key in (de)serialization.
    /// </summary>
    public string Name { get; }
}