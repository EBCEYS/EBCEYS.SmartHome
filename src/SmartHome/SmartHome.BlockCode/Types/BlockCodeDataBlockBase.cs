using JetBrains.Annotations;

namespace SmartHome.BlockCode.Types;

/// <summary>
///     The code-block data block base class.
/// </summary>
[PublicAPI]
public abstract record BlockCodeDataBlockBase
{
    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeDataBlockBase" />.
    /// </summary>
    /// <param name="dataType">The data type.</param>
    /// <exception cref="ArgumentOutOfRangeException">The <paramref name="dataType" /> is out of range.</exception>
    protected BlockCodeDataBlockBase(EBlockCodeDataType? dataType = null)
    {
        if (dataType != null && !Enum.IsDefined(dataType.Value))
            throw new ArgumentOutOfRangeException(nameof(dataType), dataType, null);
        DataType = dataType;
    }

    /// <summary>
    ///     The data type.
    /// </summary>
    public virtual EBlockCodeDataType? DataType { get; }

    /// <summary>
    ///     The additional headers.
    /// </summary>
    /// <example>
    ///     If property contains next pairs:
    ///     <code>[{'A':'B'},{'C':'D'}]</code>
    ///     The written headers will be:<br />
    ///     "A=B C=D"
    /// </example>
    /// <remarks>The key 'T' reserved for <see cref="DataType" />.</remarks>
    public virtual IReadOnlyDictionary<char, char> AdditionalHeaders { get; } = new Dictionary<char, char>();
}