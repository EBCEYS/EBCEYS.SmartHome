using System.Collections.Concurrent;
using System.Reflection;
using SmartHome.BlockCode.Attributes;

namespace SmartHome.BlockCode.Helpers;

internal static class PropertiesInfoCacheExtensions
{
    private static readonly LimitedSizeCache Cache = new(100);

    extension(PropertyInfo prop)
    {
        public BlockCodeContentAttribute[] GetBlockCodeAttributes()
        {
            return Cache.GetOrAdd(new PropInfoKey(prop),
                p => p.Source.GetCustomAttributes<BlockCodeContentAttribute>().ToArray());
        }
    }

    private readonly struct PropInfoKey(PropertyInfo prop) : IEquatable<PropInfoKey>
    {
        public PropertyInfo Source { get; } = prop;

        private int Key { get; } = $"{prop.PropertyType.FullName}:{prop.Name}".GetHashCode();

        public bool Equals(PropInfoKey other)
        {
            return Key == other.Key;
        }

        public override bool Equals(object? obj)
        {
            return obj is PropInfoKey other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Key;
        }
    }

    private class LimitedSizeCache(int maxSize) : ConcurrentDictionary<PropInfoKey, BlockCodeContentAttribute[]>
    {
        public new BlockCodeContentAttribute[] GetOrAdd(PropInfoKey key,
            Func<PropInfoKey, BlockCodeContentAttribute[]> valueFactory)
        {
            if (Count >= maxSize)
            {
                var keysToRemove = Keys.Take(Count - maxSize + 1).ToArray();
                foreach (var keyToRemove in keysToRemove)
                {
                    TryRemove(keyToRemove, out _);
                }
            }

            return base.GetOrAdd(key, valueFactory);
        }
    }
}