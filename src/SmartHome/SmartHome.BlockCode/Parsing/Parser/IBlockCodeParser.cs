using JetBrains.Annotations;
using SmartHome.BlockCode.Types.DataBlocks;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Parsing.Parser;

/// <summary>
///     The block code validator interface.
/// </summary>
[PublicAPI]
public interface IBlockCodeParser
{
    /// <summary>
    ///     Parses the <paramref name="type" /> to block-code serialization possibility.
    /// </summary>
    /// <param name="type">The type to be validated.</param>
    /// <param name="dataProperties">The array of <see cref="BlockCodeDataBlockBase" /> properties.</param>
    /// <param name="valueProperties">The array of <see cref="IBlockCodeValue" /> properties.</param>
    /// <returns>The collection of errors.</returns>
    BlockCodeValidationResult[] ParseType(Type type, out DataPropertyInfo[] dataProperties,
        out ValuePropertyInfo[] valueProperties);
}