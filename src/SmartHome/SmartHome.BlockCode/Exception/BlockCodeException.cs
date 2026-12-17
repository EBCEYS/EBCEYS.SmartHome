using JetBrains.Annotations;

namespace SmartHome.BlockCode.Exception;

/// <summary>
///     The block-code exception.
/// </summary>
[PublicAPI]
public class BlockCodeException : System.Exception
{
    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeException" />.
    /// </summary>
    public BlockCodeException()
    {
    }

    /// <summary>
    ///     Initiates the new instance of <see cref="BlockCodeException" />.
    /// </summary>
    public BlockCodeException(string? message, System.Exception? inner = null) : base(message, inner)
    {
    }
}