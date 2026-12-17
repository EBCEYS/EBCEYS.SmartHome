using System.Reflection;
using System.Text;
using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Exception;
using SmartHome.BlockCode.Parsing;
using SmartHome.BlockCode.Types;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode;

/// <summary>
///     THe block-code serializer.
/// </summary>
[PublicAPI]
public class BlockCodeSerializer(BlockCodeSerializerOptions? opts = null) : IBlockCodeSerializer
{
    private readonly BlockCodeSerializerOptions _opts = opts ?? new BlockCodeSerializerOptions();

    /// <inheritdoc />
    public int Serialize(Stream target, Type type, object value)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(value);

        if (!type.IsInstanceOfType(value))
            throw new InvalidOperationException($"The {nameof(value)} is not an instance of {type}!");

        var validationResult = _opts.Parser.ParseType(type, out var dataProps, out var valueProps);
        ThrowIfError(validationResult);

        using var sw = new StreamWriter(target, Encoding.ASCII, leaveOpen: true);

        return valueProps.Sum(p => WriteValueProperty(sw, value, p)) +
               dataProps.Sum(p => WriteDataProperty(sw, value, p));
    }

    /// <inheritdoc />
    public object Deserialize(Stream source, Type type)
    {
        throw new NotImplementedException();
    }

    private void ThrowIfError(BlockCodeValidationResult[] validationResult)
    {
        if (validationResult is { Length: > 0 }
            && validationResult.Any(x => (int)x.Criticality >= (int)_opts.MaxValidationCriticality))
            throw new BlockCodeSerializerException(validationResult);
    }

    private int WriteDataProperty(StreamWriter target, object srcValue, PropertyInfo prop)
    {
        var dataPropValidationResult = _opts.Parser.ParseType(prop.PropertyType, out _, out var valueProps);
        ThrowIfError(dataPropValidationResult);

        var header = GetDataPropString(srcValue, prop);
        target.WriteBytes(header);

        var value = prop.GetValue(srcValue);
        if (value is null) return header.Length;

        return header.Length + valueProps.Sum(p => WriteValueProperty(target, value, p));
    }

    private byte[] GetDataPropString(object value, PropertyInfo prop)
    {
        var val = prop.GetValue(value);
        if (val is not BlockCodeDataBlockBase dataBlock)
            throw new BlockCodeSerializerException(
                $"Data property {prop.PropertyType}:{prop.Name} is not {nameof(BlockCodeDataBlockBase)}!");
        var attrs = prop.GetCustomAttributes<BlockCodeContentAttribute>();
        var name = GetPropName(prop, attrs);
        var sb = new StringBuilder();
        sb.Append('[');
        sb.Append(name);
        if (dataBlock.DataType is not null)
        {
            sb.Append(' ');
            sb.Append("T=");
            sb.Append(dataBlock.DataType.ToString());
        }

        if (dataBlock.AdditionalHeaders is { Count: > 0 })
            foreach (var header in dataBlock.AdditionalHeaders)
            {
                if (!char.IsAsciiLetterOrDigit(header.Key) || !char.IsLetterOrDigit(header.Value))
                    throw new BlockCodeSerializerException(
                        $"Property {prop.PropertyType}:{prop.Name} have incorrect header [{header.Key}={header.Value}]!");
                sb.Append(' ');
                sb.Append(header.Key);
                sb.Append('=');
                sb.Append(header.Value);
            }

        sb.Append(']');
        sb.Append(BlockCodeCulture.LineSeparator);
        if (_opts.WriteIntended) sb.Append('\n');

        var chars = FormatString(sb.ToString());
        return Encoding.ASCII.GetBytes(chars);
    }

    private int WriteValueProperty(StreamWriter target, object value, PropertyInfo prop)
    {
        var sb = new StringBuilder();
        var attrs = prop.GetCustomAttributes<BlockCodeContentAttribute>();
        var name = GetPropName(prop, attrs);
        if (prop.GetValue(value) is not IBlockCodeValue val)
            throw new BlockCodeSerializerException(
                $"Property {prop.PropertyType}:{prop.Name} is not {nameof(IBlockCodeValue)}!");

        sb.Append(name);
        sb.Append('=');
        sb.Append(WriteValue());
        sb.Append(BlockCodeCulture.LineSeparator);
        if (_opts.WriteIntended) sb.Append('\n');

        var bytes = Encoding.ASCII.GetBytes(FormatString(sb.ToString()));
        target.WriteBytes(bytes);
        return bytes.Length;

        string WriteValue()
        {
            var valueString = val.GetValue;

            // do not remove checking null block. The custom implementation of IBlockCodeValue could return null
            // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
            if (valueString is null) return BlockCodeCulture.Null;
            if (val is BlockCodeString) valueString = $"\"{valueString}\"";

            return valueString;
        }
    }

    private static string GetPropName(PropertyInfo prop, IEnumerable<BlockCodeContentAttribute> attrs)
    {
        return (attrs.FirstOrDefault(x => x is BlockCodePropertyNameAttribute) as BlockCodePropertyNameAttribute)
            ?.Name ?? prop.Name;
    }

    private string FormatString(string src)
    {
        switch (_opts.Case)
        {
            default:
            case EBlockCodeCase.Original:
                return src;
            case EBlockCodeCase.Lower:
                return src.ToLowerInvariant();
            case EBlockCodeCase.Upper:
                return src.ToUpperInvariant();
        }
    }
}

file static class StreamWriterExtensions
{
    extension(StreamWriter writer)
    {
        public void WriteBytes(ReadOnlySpan<byte> src)
        {
            writer.Write(Encoding.ASCII.GetString(src));
        }
    }
}