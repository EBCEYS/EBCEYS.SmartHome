using JetBrains.Annotations;
using SmartHome.BlockCode.Types.DataBlocks;

namespace SmartHome.BlockCode.Types.Initializer;

/// <summary>
///     The block code instance initializer interface.
/// </summary>
[PublicAPI]
public interface IBlockCodeInstanceInitializer
{
    /// <summary>
    ///     Creates the datablock instance.
    /// </summary>
    /// <param name="type">The data block instance type.</param>
    /// <param name="parameters">The parameters.</param>
    /// <returns>The new instance of <see cref="BlockCodeDataBlockBase" />.</returns>
    BlockCodeDataBlockBase? CreateDataBlockInstance(Type type, InstanceParameters parameters);

    /// <summary>
    ///     Creates the whole instance of specified <paramref name="type" /> with specified <paramref name="parameters" />.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <param name="parameters">The parameters.</param>
    /// <returns>The new insntace of <paramref name="type" />.</returns>
    object? CreateWholeInstance(Type type, InstanceParameters parameters);
}