using System.Reflection;
using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Parsing.Extensions;

namespace SmartHome.BlockCode.Types.Initializer;

/// <summary>
///     The default implementation of <see cref="IBlockCodeInstanceInitializer" />.
/// </summary>
[PublicAPI]
public sealed class BlockCodeInstanceInitializer : IBlockCodeInstanceInitializer
{
    /// <inheritdoc />
    public BlockCodeDataBlockBase? CreateDataBlockInstance(Type type, InstanceParameters parameters)
    {
        if (!type.IsSubclassOf(typeof(BlockCodeDataBlockBase)))
        {
            throw new InvalidOperationException($"The {nameof(type)} should be a {nameof(BlockCodeDataBlockBase)}");
        }

        var ctor = type.GetConstructors(BindingFlags.Public)
                       .FirstOrDefault(c => c.GetCustomAttribute<BlockCodeConstructorAttribute>() == null)
                   ?? type.GetConstructor(parameters.Select(x => x.PropertyInfo.PropertyType).ToArray());

        var prop = type.GetMetaPropertiesFromBlockBase();

        var instance = ctor != null
            ? ctor.Invoke(parameters.Select(x => x.Value).ToArray())
            : CreateConstructorlessInstance(type, parameters);

        if (parameters.TryGetPropertyValue(prop.Data, out var data)
            && parameters.TryGetPropertyValue(prop.Headers, out var headers))
        {
            prop.SetValues(data.Value.Value, headers.Value.Value, instance);
        }

        return (BlockCodeDataBlockBase?)instance;
    }

    /// <inheritdoc />
    public object? CreateWholeInstance(Type type, InstanceParameters parameters)
    {
        var ctor = type.GetConstructors(BindingFlags.Public)
                       .FirstOrDefault(c => c.GetCustomAttribute<BlockCodeConstructorAttribute>() == null)
                   ?? type.GetConstructor(parameters.Select(x => x.PropertyInfo.PropertyType).ToArray());
        return ctor != null
            ? ctor.Invoke(parameters.Select(x => x.Value).ToArray())
            : CreateConstructorlessInstance(type, parameters);
    }

    private static object? CreateConstructorlessInstance(Type type, InstanceParameters parameters)
    {
        var instance = Activator.CreateInstance(type);

        foreach (var param in parameters)
        {
            param.Set(instance);
        }

        return instance;
    }
}