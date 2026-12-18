using JetBrains.Annotations;
using SmartHome.BlockCode.Parsing;
using SmartHome.BlockCode.Parsing.Extensions;

namespace SmartHome.BlockCode.Types.Converters;

/// <summary>
///     The block code type converter base class.
/// </summary>
/// <remarks>This is a low level class. Use <see cref="BlockCodeTypeConverter{TType}" /> instead.</remarks>
[PublicAPI]
public abstract class BlockCodeTypeConverter
{
    /// <summary>
    ///     The type to be converted.
    /// </summary>
    public abstract Type Type { get; }

    /// <summary>
    ///     Serializes the <paramref name="value" /> to string.
    /// </summary>
    /// <param name="value">The source value.</param>
    /// <param name="propertyInfo">The property info.</param>
    /// <returns>The serialied string.</returns>
    public abstract string Serialize(object? value, ValuePropertyInfo? propertyInfo);

    /// <summary>
    ///     Deserializes the <paramref name="line" /> to a new instance of <see cref="Type" />.
    /// </summary>
    /// <param name="line">The source line.</param>
    /// <param name="propertyInfo">The property info.</param>
    /// <returns>The new instance of <see cref="Type" /> or null.</returns>
    public abstract object? Deserialize(string line, ValuePropertyInfo? propertyInfo);
}

/// <summary>
///     The block-code type converter base.
/// </summary>
/// <typeparam name="TType">The type to be converted.</typeparam>
[PublicAPI]
public abstract class BlockCodeTypeConverter<TType> : BlockCodeTypeConverter
{
    /// <summary>
    ///     The type to be converted.
    /// </summary>
    public override Type Type => typeof(TType);

    /// <summary>
    ///     Serializes the <paramref name="value" /> to string.
    /// </summary>
    /// <param name="value">The source value.</param>
    /// <param name="propertyInfo">The property info.</param>
    /// <returns>The serialied string.</returns>
    public abstract string? Serialize(TType? value, ValuePropertyInfo? propertyInfo);

    /// <inheritdoc />
    public override string Serialize(object? value, ValuePropertyInfo? propertyInfo)
    {
        if (value is TType typedValue)
        {
            return Serialize(typedValue, propertyInfo) ?? BlockCodeCulture.Null;
        }

        return Type.IsNullableBlockCodeValue()
            ? Serialize(default, propertyInfo) ?? BlockCodeCulture.Null
            : throw new InvalidOperationException($"The given value is not a {Type.FullName}");
    }

    /// <summary>
    ///     Deserializes the <paramref name="line" /> to a new instance of <typeparamref name="TType" />.
    /// </summary>
    /// <param name="line">The source line.</param>
    /// <param name="propertyInfo">The property info.</param>
    /// <returns>The new instance of <typeparamref name="TType" />.</returns>
    public abstract TType DeserializeVal(string line, ValuePropertyInfo? propertyInfo);

    /// <inheritdoc />
    public override object? Deserialize(string line, ValuePropertyInfo? propertyInfo)
    {
        return DeserializeVal(line, propertyInfo);
    }
}