using JetBrains.Annotations;

namespace SmartHome.BlockCode.Types.Values;

/// <summary>
///     The block code value interface.
/// </summary>
[PublicAPI]
public interface IBlockCodeValue
{
    /// <summary>
    ///     Gets the string representation of block-code value.
    /// </summary>
    /// <returns>The string representation.</returns>
    string GetValue { get; }
}