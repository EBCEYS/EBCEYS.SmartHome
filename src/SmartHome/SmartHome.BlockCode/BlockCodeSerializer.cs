using System.Diagnostics.CodeAnalysis;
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

    #region MetaMethods

    private void ThrowIfError(BlockCodeValidationResult[] validationResult)
    {
        if (validationResult is { Length: > 0 }
            && validationResult.Any(x => (int)x.Criticality >= (int)_opts.MaxValidationCriticality))
            throw new BlockCodeSerializerException(validationResult);
    }

    #endregion

    #region Serialization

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

    private int WriteDataProperty(StreamWriter target, object srcValue, DataPropertyInfo prop)
    {
        var dataPropValidationResult = _opts.Parser.ParseType(prop.Type, out _, out var valueProps);
        ThrowIfError(dataPropValidationResult);

        var header = GetDataPropString(srcValue, prop);
        target.WriteBytes(header, _opts.Case);

        var value = prop.PropertyInfo.GetValue(srcValue);
        if (value is null) return header.Length;

        return header.Length + valueProps.Sum(p => WriteValueProperty(target, value, p));
    }

    private byte[] GetDataPropString(object value, DataPropertyInfo prop)
    {
        var dataBlock = prop.GetBase(value);
        if (dataBlock is null) return [];
        var sb = new StringBuilder();
        sb.Append('[');
        sb.Append(prop.Name);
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
                        $"Property {prop.Type}:{prop.Name} have incorrect header [{header.Key}={header.Value}]!");
                sb.Append(' ');
                sb.Append(header.Key);
                sb.Append('=');
                sb.Append(header.Value);
            }

        sb.Append(']');
        sb.Append(BlockCodeCulture.LineSeparator);
        if (_opts.WriteIntended) sb.Append('\n');

        var chars = sb.ToString().FormatString(_opts.Case);
        return Encoding.ASCII.GetBytes(chars);
    }

    private int WriteValueProperty(StreamWriter target, object value, ValuePropertyInfo prop)
    {
        var sb = new StringBuilder();

        sb.Append(prop.Name);
        sb.Append('=');
        sb.Append(WriteValue());
        sb.Append(BlockCodeCulture.LineSeparator);
        if (_opts.WriteIntended) sb.Append('\n');

        var bytes = Encoding.ASCII.GetBytes(sb.ToString());
        target.WriteBytes(bytes, _opts.Case);
        return bytes.Length;

        string WriteValue()
        {
            var valueBase = prop.GetBase(value);
            var valueString = valueBase?.GetValue;

            // do not remove checking null block. The custom implementation of IBlockCodeValue could return null
            // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
            if (valueString is null) return BlockCodeCulture.Null;
            if (valueBase is BlockCodeString) valueString = $"\"{valueString}\"";

            return valueString;
        }
    }

    #endregion

    #region Deserialization

    /// <inheritdoc />
    public object? Deserialize(Stream source, Type type)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(type);

        var errs = _opts.Parser.ParseType(type, out var datas, out var vals);
        ThrowIfError(errs);

        source.Seek(0, SeekOrigin.Begin);
        using var sr = new StreamReader(source, Encoding.ASCII, leaveOpen: true);

        var parameters = new Dictionary<string, (object?, PropertyInfo)>();
        var dataToParameters = new Dictionary<string, Dictionary<string, (object?, ValuePropertyInfo)>>();
        var valsDict = vals.ToDictionary(x => x.Name);
        var datasDict = datas.ToDictionary(x => x.Name);
        (string Name, Dictionary<string, ValuePropertyInfo> Props)? currentData = null;
        while (sr.ReadTillNewLine(_opts.Case) is { } line)
        {
            if (currentData.HasValue)
            {
                if (line.TryFormatToValue(out var dataValName, out var dataValValue)
                    && currentData.Value.Props.TryGetValue(dataValName, out var dataValProps))
                {
                    dataToParameters[currentData.Value.Name][dataValName] =
                        (_opts.Converter.ConvertTo(dataValValue.Trim(), dataValProps), dataValProps);
                    continue;
                }
            }
            else
            {
                if (line.TryFormatToValue(out var name, out var value))
                    if (valsDict.TryGetValue(name, out var info))
                    {
                        parameters[name] = (_opts.Converter.ConvertTo(value.Trim(), info), info.PropertyInfo);
                        continue;
                    }
            }

            if (line.TryFormatToData(out var dataName, out _) && datasDict.TryGetValue(dataName, out var data))
            {
                _opts.Parser.ParseType(data.Type, out _,
                    out var valProps); // no need to check validation errors cause them were checked by parser earlier
                currentData =
                    new ValueTuple<string, Dictionary<string, ValuePropertyInfo>>(dataName,
                        valProps.ToDictionary(x => x.Name));
                dataToParameters[dataName] = new Dictionary<string, (object?, ValuePropertyInfo)>();
            }
        }

        if (dataToParameters.Count != 0)
            foreach (var dataToCreate in dataToParameters)
            {
                var dataInfo = datasDict[dataToCreate.Key];
                var ctor = dataInfo.Type
                               .GetConstructors(BindingFlags.Public)
                               .FirstOrDefault(c => c.GetCustomAttribute<BlockCodeConstructorAttribute>() == null)
                           ?? dataInfo.Type.GetConstructor(dataToCreate.Value.Select(x => x.Value.Item2.Type)
                               .ToArray());
                var ctorParams = dataToCreate.Value.Select(x => x.Value.Item1).ToArray();
                var instance = ctor != null
                    ? ctor.Invoke(ctorParams)
                    : CreateInstance(dataInfo.Type,
                        dataToCreate.Value.ToDictionary(x => x.Key, x => (x.Value.Item1, x.Value.Item2.PropertyInfo)));
                parameters[dataToCreate.Key] = (instance, dataInfo.PropertyInfo);
            }

        if (parameters.Count > 0)
        {
            var ctor = type.GetConstructors(BindingFlags.Public)
                           .FirstOrDefault(c => c.GetCustomAttribute<BlockCodeConstructorAttribute>() == null)
                       ?? type.GetConstructor(parameters.Values.Select(x => x.Item2.PropertyType).ToArray());
            var ctorParams = parameters.Values.Select(x => x.Item1).ToArray();
            return ctor != null
                ? ctor.Invoke(ctorParams)
                : CreateInstance(type, parameters);
        }

        return Activator.CreateInstance(type);
    }

    private static object? CreateInstance(Type type,
        Dictionary<string, (object?, PropertyInfo)> parameters)
    {
        var instance = Activator.CreateInstance(type);

        foreach (var param in parameters) param.Value.Item2.SetValue(instance, param.Value.Item1);

        return instance;
    }

    #endregion
}

file static class StreamWriterExtensions
{
    extension(StreamWriter writer)
    {
        public void WriteBytes(ReadOnlySpan<byte> src, EBlockCodeCase @case)
        {
            writer.Write(Encoding.ASCII.GetString(src).FormatString(@case));
        }
    }

    extension(StreamReader reader)
    {
        public string? ReadTillNewLine(EBlockCodeCase @case)
        {
            var sb = new StringBuilder();
            var read = 0;
            var buffer = new char[1];
            var index = reader.Peek();
            if (index == -1) return null;
            do
            {
                var i = reader.Read(buffer, 0, 1);
                if (i == 0) return sb.ToString().FormatString(@case);
                read += i;
                var symbol = buffer[0];
                sb.Append(symbol);
                if (symbol == BlockCodeCulture.LineSeparator) return sb.ToString().FormatString(@case);
            } while (read < 256);

            throw new BlockCodeSerializerException(
                $"The value at index: {index} is greater then 256 symbols! Line: {sb}");
        }
    }

    extension(string? line)
    {
        public bool TryFormatToValue([NotNullWhen(true)] out string? name, [NotNullWhen(true)] out string? value)
        {
            name = null;
            value = null;
            var trimmedLine = line?.Trim(' ', '\r', 'n');
            if (string.IsNullOrWhiteSpace(trimmedLine) || !trimmedLine.EndsWith(BlockCodeCulture.LineSeparator) ||
                trimmedLine.StartsWith('[')) return false;

            var splited = trimmedLine.TrimEnd(BlockCodeCulture.LineSeparator).Split('=');

            if (splited.Length != 2) return false;

            var toName = splited[0].Trim();
            var toValue = splited[1].Trim();
            if (string.IsNullOrWhiteSpace(toName) || string.IsNullOrWhiteSpace(toValue)) return false;
            name = toName;
            value = toValue;
            return true;
        }

        public bool TryFormatToData([NotNullWhen(true)] out string? name,
            [NotNullWhen(true)] out IReadOnlyDictionary<char, char>? headers)
        {
            name = null;
            headers = null;
            var trimmedLine = line?.Trim(' ', '\r', '\n');
            if (string.IsNullOrWhiteSpace(trimmedLine) || !trimmedLine.EndsWith(BlockCodeCulture.LineSeparator))
                return false;

            var outOfSeparator = trimmedLine.TrimEnd(BlockCodeCulture.LineSeparator);

            if (outOfSeparator.Length == 0 || !(outOfSeparator.StartsWith('[') && outOfSeparator.EndsWith(']')))
                return false;

            var pure = outOfSeparator.Trim('[', ']');

            var splited = pure.Split(' ');

            switch (splited.Length)
            {
                case 0:
                    return false;
                case 1:
                    name = splited[0];
                    headers = new Dictionary<char, char>();
                    return true;
                default:
                {
                    name = splited[0];
                    var rawHeaders = splited[1..];
                    var toHeaders = new Dictionary<char, char>(rawHeaders.Length);
                    foreach (var header in rawHeaders)
                    {
                        var vals = header.Split('=').Where(x => !string.IsNullOrWhiteSpace(x) && x.Length == 1)
                            .ToArray();
                        if (vals.Length != 2)
                            throw new BlockCodeSerializerException(
                                $"The headers in data '{name}' are incorrect! Value: {header}");
                        toHeaders.Add(vals[0][0], vals[1][0]);
                    }

                    headers = toHeaders;
                    return true;
                }
            }
        }

        public string FormatString(EBlockCodeCase @case)
        {
            ArgumentNullException.ThrowIfNull(line);

            switch (@case)
            {
                default:
                case EBlockCodeCase.Original:
                    return line;
                case EBlockCodeCase.Lower:
                    return line.ToLowerInvariant();
                case EBlockCodeCase.Upper:
                    return line.ToUpperInvariant();
            }
        }
    }
}