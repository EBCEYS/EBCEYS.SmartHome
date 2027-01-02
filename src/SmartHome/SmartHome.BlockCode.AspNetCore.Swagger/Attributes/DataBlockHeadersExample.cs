using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Types.DataBlocks;

namespace SmartHome.BlockCode.AspNetCore.Swagger.Attributes;

/// <summary>
///     The data-block headers example attribute.
/// </summary>
/// <param name="chars">The character pairs for the data-block headers.</param>
[PublicAPI]
[AttributeUsage(AttributeTargets.Class)]
public class DataBlockHeadersExample((char, char)[] chars) : BlockCodeContentAttribute
{
    /// <summary>
    ///     The example data-block headers.
    /// </summary>
    public DataBlockHeaders Example { get; } =
        new(chars.ToDictionary(c => new DataBlockHeaderKey(c.Item1), c => new DataBlockHeaderValue(c.Item2)));
}