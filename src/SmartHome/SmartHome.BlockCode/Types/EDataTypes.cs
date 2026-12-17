using JetBrains.Annotations;

namespace SmartHome.BlockCode.Types;

/// <summary>
///     The code-block data types.
/// </summary>
[PublicAPI]
public enum EBlockCodeDataType
{
    /// <summary>
    ///     The data.
    /// </summary>
    D = 1,

    /// <summary>
    ///     The battery.
    /// </summary>
    B = 2,

    /// <summary>
    ///     The command.
    /// </summary>
    C = 3
}