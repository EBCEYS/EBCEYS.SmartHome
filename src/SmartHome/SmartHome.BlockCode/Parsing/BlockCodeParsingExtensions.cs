using System.Reflection;
using JetBrains.Annotations;
using SmartHome.BlockCode.Types;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Parsing;

/// <summary>
///     The block-code parsing extensions.
/// </summary>
[PublicAPI]
public static class BlockCodeParsingExtensions
{
    /// <summary>
    ///     The <see cref="PropertyInfo" /> extensions.
    /// </summary>
    /// <param name="propInfo">The property info.</param>
    extension(PropertyInfo propInfo)
    {
        /// <summary>
        ///     Checks the <see cref="PropertyInfo" /> is assignable to <see cref="IBlockCodeValue" />.
        /// </summary>
        /// <returns>true if assignable; otherwise false.</returns>
        public bool IsBlockCodeValue()
        {
            return propInfo.PropertyType.GetInterface(nameof(IBlockCodeValue)) != null
                   || (propInfo.PropertyType.IsGenericType
                       && propInfo.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>)
                       && propInfo.PropertyType.GenericTypeArguments.Any(t =>
                           t.GetInterface(nameof(IBlockCodeValue)) != null));
        }

        /// <summary>
        ///     Checks the <see cref="PropertyInfo" /> is assignable to <see cref="BlockCodeDataBlockBase" />.
        /// </summary>
        /// <returns>true if assignable; otherwise false.</returns>
        public bool IsBlockCodeData()
        {
            return propInfo.PropertyType.IsSubclassOf(typeof(BlockCodeDataBlockBase))
                   || (Nullable.GetUnderlyingType(propInfo.PropertyType) == null
                       && propInfo.PropertyType.BaseType == typeof(BlockCodeDataBlockBase));
        }
    }
}