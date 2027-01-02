using JetBrains.Annotations;
using SmartHome.BlockCode.Exception;
using SmartHome.BlockCode.Parsing;
using SmartHome.BlockCode.Parsing.Extensions;
using SmartHome.BlockCode.Parsing.Parser;
using SmartHome.BlockCode.Parsing.ParsingFactories;
using SmartHome.BlockCode.Types.Initializer;

namespace SmartHome.BlockCode;

/// <summary>
///     THe block-code serializer.
/// </summary>
[PublicAPI]
public class BlockCodeSerializer : IBlockCodeSerializer
{
    private readonly DataBlockFactory _dataBlockFactory;

    private readonly ValueBlockFactory _valueFactory;

    /// <summary>
    ///     THe block-code serializer.
    /// </summary>
    public BlockCodeSerializer(BlockCodeSerializerOptions? opts = null)
    {
        Options = opts ?? new BlockCodeSerializerOptions();
        _valueFactory = new ValueBlockFactory(Options);
        _dataBlockFactory = new DataBlockFactory(Options);
    }

    /// <summary>
    ///     The serializer options.
    /// </summary>
    public BlockCodeSerializerOptions Options { get; }

    private static IEqualityComparer<string> DeserializingComparer => StringComparer.InvariantCultureIgnoreCase;

    /// <summary>
    ///     Gets the <see cref="BlockCodeSerializer" /> instance with default <see cref="BlockCodeSerializerOptions" />.
    /// </summary>
    public static IBlockCodeSerializer Instance => new BlockCodeSerializer(new BlockCodeSerializerOptions());

    #region Deserialization

    /// <inheritdoc />
    public object? Deserialize(Stream source, Type type)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(type);

        var errs = Options.Parser.ParseType(type, out var datas, out var vals);
        ThrowIfError(errs);

        var parameters = new InstanceParameters();
        var dataToParameters = new Dictionary<string, InstanceParameters>(DeserializingComparer);
        var valsDict = vals.ToDictionary(x => x.Name, DeserializingComparer);
        var datasDict = datas.ToDictionary(x => x.Name, DeserializingComparer);
        (string Name, Dictionary<string, ValuePropertyInfo> Props)?
            currentData = null;
        while (Options.StreamProcessor.TryReadToken(source, out var token) > 0)
        {
            if (currentData.HasValue)
            {
                if (_valueFactory.TryGetValueBlock(token, out var dataValName, out var dataValValue)
                    && currentData.Value.Props.TryGetValue(dataValName, out var dataValProps))
                {
                    dataToParameters[currentData.Value.Name].Add(
                        new PropertyValue(Options.Converter.ConvertTo(dataValValue.Trim(), dataValProps),
                            dataValProps.PropertyInfo));
                    continue;
                }
            }
            else
            {
                if (_valueFactory.TryGetValueBlock(token, out var name, out var value))
                {
                    if (valsDict.TryGetValue(name, out var info))
                    {
                        parameters.Add(new PropertyValue(Options.Converter.ConvertTo(value.Trim(), info),
                            info.PropertyInfo));
                        continue;
                    }
                }
            }

            if (_dataBlockFactory.TryGetDataBlock(token, out var dataName, out var headers) &&
                datasDict.TryGetValue(dataName, out var data))
            {
                Options.Parser.ParseType(data.Type, out _, out var valProps);
                // no need to check validation errors cause them were checked by parser earlier
                var metaProps = data.Type.GetMetaPropertiesFromBlockBase();
                currentData = (dataName, valProps.ToDictionary(x => x.Name, x => x, DeserializingComparer));

                dataToParameters[dataName] = new InstanceParameters
                {
                    new PropertyValue(headers, metaProps.Headers)
                };
            }
        }

        if (dataToParameters.Count != 0)
        {
            foreach (var dataToCreate in dataToParameters)
            {
                var dataInfo = datasDict[dataToCreate.Key];
                var instance = Options.InstanceInitializer.CreateDataBlockInstance(dataInfo.Type, dataToCreate.Value);
                parameters.Add(new PropertyValue(instance, dataInfo.PropertyInfo));
            }
        }

        if (parameters.Count > 0)
        {
            return Options.InstanceInitializer.CreateWholeInstance(type, parameters);
        }

        return Activator.CreateInstance(type);
    }

    #endregion

    #region MetaMethods

    private void ThrowIfError(BlockCodeValidationResult[] validationResult)
    {
        if (validationResult is { Length: > 0 }
            && validationResult.Any(x => (int)x.Criticality >= (int)Options.MaxValidationCriticality))
        {
            throw new BlockCodeSerializerException(validationResult);
        }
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
        {
            throw new InvalidOperationException($"The {nameof(value)} is not an instance of {type}!");
        }

        var validationResult = Options.Parser.ParseType(type, out var dataProps, out var valueProps);
        ThrowIfError(validationResult);

        return valueProps.Sum(p => WriteValueProperty(target, value, p)) +
               dataProps.Sum(p => WriteDataProperty(target, value, p));
    }

    private int WriteDataProperty(Stream target, object srcValue, DataPropertyInfo prop)
    {
        var dataPropValidationResult = Options.Parser.ParseType(prop.Type, out _, out var valueProps);
        ThrowIfError(dataPropValidationResult);

        var block = prop.GetBase(srcValue);

        if (block is null)
        {
            return 0;
        }

        var blockBytes = _dataBlockFactory.Create(prop.Name, block);

        Options.StreamProcessor.WriteToken(target, blockBytes);

        var value = prop.PropertyInfo.GetValue(srcValue);

        if (value is null)
        {
            return blockBytes.Length;
        }

        return blockBytes.Length + valueProps.Sum(p => WriteValueProperty(target, value, p));
    }

    private int WriteValueProperty(Stream target, object value, ValuePropertyInfo prop)
    {
        var valueBase = prop.GetBase(value);
        var valueString = Options.Converter.ConvertFrom(valueBase, prop);

        if (valueString is null)
        {
            return 0;
        }

        var bytes = _valueFactory.Create(prop.Name, valueString);

        Options.StreamProcessor.WriteToken(target, bytes);

        return bytes.Length;
    }

    #endregion
}