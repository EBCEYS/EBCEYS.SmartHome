using SmartHome.BlockCode.Types;

namespace SmartHome.BlockCode.Attributes;

/// <summary>
///     The attribute indicates the property is a part of base <see cref="BlockCodeDataBlockBase" />.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
internal sealed class BlockCodeDataBlockMetaData(EBlockCodeDataBlockType type) : BlockCodeAttribute
{
    public EBlockCodeDataBlockType Type { get; } = type;
}

internal enum EBlockCodeDataBlockType
{
    DataProperty,
    HeadersProperty
}