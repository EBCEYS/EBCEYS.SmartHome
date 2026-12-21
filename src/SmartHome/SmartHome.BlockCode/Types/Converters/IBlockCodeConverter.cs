using JetBrains.Annotations;
using SmartHome.BlockCode.Parsing;

namespace SmartHome.BlockCode.Types.Converters;

/// <summary>
///     The block-code values converter.
/// </summary>
[PublicAPI]
public interface IBlockCodeConverter
{
    /// <summary>
    ///     Converts the <paramref name="value" /> to an instance of <paramref name="targetType" />.
    /// </summary>
    /// <param name="value">The value to be converted.</param>
    /// <param name="targetType">The target type.</param>
    /// <returns>The null if <paramref name="value" /> is null; otherwise the new instance of <paramref name="targetType" />.</returns>
    /// <remarks>The <paramref name="value" /> will be sent here as null or already formatted.</remarks>
    object? ConvertTo(string? value, ValuePropertyInfo targetType);

    /// <summary>
    ///     Converts <paramref name="value" /> to <see cref="string" />.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="valueType">The value type.</param>
    /// <returns>The string representation of <paramref name="value" />.</returns>
    string? ConvertFrom(object? value, ValuePropertyInfo valueType);
}