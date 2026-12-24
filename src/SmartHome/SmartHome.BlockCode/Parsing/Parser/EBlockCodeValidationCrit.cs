using JetBrains.Annotations;

namespace SmartHome.BlockCode.Parsing.Parser;

/// <summary>
///     Indicates the criticality of validation error.
/// </summary>
[PublicAPI]
public enum EBlockCodeValidationCrit
{
    /// <summary>
    ///     The normal.
    /// </summary>
    Normal = 1,

    /// <summary>
    ///     The warning.
    /// </summary>
    Warning = 2,

    /// <summary>
    ///     The critical.
    /// </summary>
    Critical = 3
}