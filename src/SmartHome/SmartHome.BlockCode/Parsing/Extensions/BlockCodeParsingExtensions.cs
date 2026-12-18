using System.Reflection;
using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Types;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.Parsing.Extensions;

/// <summary>
///     The block-code parsing extensions.
/// </summary>
[PublicAPI]
public static class BlockCodeParsingExtensions
{
    /// <summary>
    ///     The <see cref="Type" /> extensions.
    /// </summary>
    /// <param name="propInfo">The property info.</param>
    extension(Type propInfo)
    {
        /// <summary>
        ///     Checks the <see cref="Type" /> is assignable to <see cref="IBlockCodeValue" />.
        /// </summary>
        /// <returns>true if assignable; otherwise false.</returns>
        public bool IsBlockCodeValue()
        {
            return propInfo.GetInterface(nameof(IBlockCodeValue)) != null || propInfo.IsNullableBlockCodeValue();
        }

        /// <summary>
        ///     Checks the <see cref="Type" /> is assignable to <c><see cref="IBlockCodeValue" />?</c>.
        /// </summary>
        /// <returns>true if type is nullable <see cref="IBlockCodeValue" />; otherwise false.</returns>
        public bool IsNullableBlockCodeValue()
        {
            return propInfo.IsGenericType
                   && propInfo.GetGenericTypeDefinition() == typeof(Nullable<>)
                   && propInfo.GenericTypeArguments.Any(t =>
                       t.GetInterface(nameof(IBlockCodeValue)) != null);
        }

        /// <summary>
        ///     Checks the <see cref="Type" /> is assignable to <see cref="BlockCodeDataBlockBase" />.
        /// </summary>
        /// <returns>true if assignable; otherwise false.</returns>
        public bool IsBlockCodeData()
        {
            return propInfo.IsSubclassOf(typeof(BlockCodeDataBlockBase))
                   || (Nullable.GetUnderlyingType(propInfo) == null
                       && propInfo.BaseType == typeof(BlockCodeDataBlockBase));
        }

        /// <summary>
        ///     Gets the <see cref="BlockCodeDataBlockBase" /> base properties in specified type.
        /// </summary>
        /// <returns>The data and headers property.</returns>
        /// <exception cref="InvalidOperationException">If received type is not <see cref="BlockCodeDataBlockBase" />.</exception>
        public BlockCodeDataBlockBaseProperties GetMetaPropertiesFromBlockBase()
        {
            if (!(propInfo == typeof(BlockCodeDataBlockBase) || propInfo.IsSubclassOf(typeof(BlockCodeDataBlockBase))))
            {
                throw new InvalidOperationException(
                    $"The {propInfo.FullName} is not {typeof(BlockCodeDataBlockBase).FullName}!");
            }

            var allProps = propInfo
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(prop =>
                    prop is { CanRead: true, CanWrite: true } &&
                    prop.DeclaringType != propInfo &&
                    prop.DeclaringType is { IsClass: true, IsAbstract: true }
                )
                .Select(x => new { MetaAttr = x.GetCustomAttribute<BlockCodeDataBlockMetaData>(), Prop = x })
                .Where(x => x.MetaAttr != null)
                .ToDictionary(x => x.MetaAttr!.Type, x => x.Prop);

            return new BlockCodeDataBlockBaseProperties(
                allProps[EBlockCodeDataBlockType.DataProperty],
                allProps[EBlockCodeDataBlockType.HeadersProperty]);
        }
    }
}