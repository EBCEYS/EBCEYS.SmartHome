using JetBrains.Annotations;

namespace SmartHome.BlockCode;

/// <summary>
///     The block-code serialization cases.
/// </summary>
[PublicAPI]
public enum EBlockCodeCase
{
    /// <summary>
    ///     The original.
    /// </summary>
    Original = 1,

    /// <summary>
    ///     The lower.
    /// </summary>
    Lower = 2,

    /// <summary>
    ///     The upper.
    /// </summary>
    Upper = 3
}