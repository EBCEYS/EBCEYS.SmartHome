using System.Collections.Concurrent;
using System.Reflection;
using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Parsing.Extensions;

namespace SmartHome.BlockCode.Parsing.Parser;

/// <summary>
///     The block code parser.
/// </summary>
[PublicAPI]
public sealed class BlockCodeParser(BlockCodeParserOptions opts) : IBlockCodeParser
{
    private readonly
        ConcurrentDictionary<Type, (BlockCodeValidationResult[] Validation, DataPropertyInfo[] DataProps,
            ValuePropertyInfo[]
            ValueProps)>
        _cache = new();

    /// <inheritdoc />
    public BlockCodeValidationResult[] ParseType(Type type, out DataPropertyInfo[] dataProperties,
        out ValuePropertyInfo[] valueProperties)
    {
        if (opts.UseCache && _cache.TryGetValue(type, out var cached))
        {
            dataProperties = cached.DataProps;
            valueProperties = cached.ValueProps;
            return cached.Validation;
        }

        var val = Process(type, out dataProperties, out valueProperties);

        Cache(type, val, dataProperties, valueProperties);

        return val;
    }

    private BlockCodeValidationResult[] Process(Type type, out DataPropertyInfo[] dataProperties,
        out ValuePropertyInfo[] valueProperties)
    {
        dataProperties = [];
        valueProperties = [];

        var pubProps = GetPublicProperties(type);

        if (pubProps.Length == 0)
        {
            return
            [
                new BlockCodeValidationResult(type, null,
                    $"The {type.FullName} has no public properties with setter and getter.",
                    EBlockCodeValidationCrit.Normal)
            ];
        }

        var baseProps = GetValueProperties(pubProps);

        var dataProps = GetDataProperties(pubProps);

        if (baseProps.Length == 0 && dataProps.Length == 0)
        {
            return
            [
                new BlockCodeValidationResult(type, null, $"The {type.FullName} has no code-block properties.",
                    EBlockCodeValidationCrit.Normal)
            ];
        }

        var checkDataResult = CheckDataProps(type, pubProps).ToArray();

        if (checkDataResult.Length != 0)
        {
            return checkDataResult;
        }

        valueProperties = baseProps;
        dataProperties = dataProps;
        return [];
    }

    private void Cache(Type sourceType, BlockCodeValidationResult[] validationResults, DataPropertyInfo[] dataProps,
        ValuePropertyInfo[] valueProps)
    {
        if (opts.UseCache)
        {
            if (_cache.Count == opts.CacheSize)
            {
                _cache.TryRemove(_cache.First());
            }

            _cache.AddOrUpdate(sourceType, (validationResults, dataProps, valueProps),
                (_, _) => (validationResults, dataProps, valueProps));
        }
    }

    private static ValuePropertyInfo[] GetValueProperties(PropertyInfo[] pubProps)
    {
        return pubProps
            .Where(x => x.PropertyType.IsBlockCodeValue())
            .Select(x => new ValuePropertyInfo(x))
            .ToArray();
    }

    private static DataPropertyInfo[] GetDataProperties(PropertyInfo[] pubProps)
    {
        return pubProps
            .Where(x => x.PropertyType.IsBlockCodeData())
            .Select(x => new DataPropertyInfo(x))
            .ToArray();
    }

    private static PropertyInfo[] GetPublicProperties(Type type)
    {
        var props = type.GetProperties
                (BindingFlags.Instance | BindingFlags.Public)
            .Where(x =>
                x is { CanRead: true, CanWrite: true } &&
                x.GetCustomAttribute<BlockCodeIgnoreAttribute>() == null);

        return props.ToArray();
    }

    private IEnumerable<BlockCodeValidationResult> CheckDataProps(Type sourceType, PropertyInfo[] props)
    {
        foreach (var prop in props)
        {
            var publicProperties = GetDataProperties(GetPublicProperties(prop.PropertyType));
            if (publicProperties.Length != 0)
            {
                yield return new BlockCodeValidationResult(
                    sourceType,
                    prop,
                    $"Property contains data properties! {string.Join(Environment.NewLine, publicProperties.Select(x => $"{x.Type} {x.Name}"))}",
                    EBlockCodeValidationCrit.Critical);
            }
        }
    }
}