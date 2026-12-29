using System.Collections;
using System.Collections.Frozen;
using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;

namespace SmartHome.BlockCode.Types.DataBlocks;

/// <summary>
///     The code-block data block base class.
/// </summary>
[PublicAPI]
public abstract record BlockCodeDataBlockBase
{
    /// <summary>
    ///     The additional headers.
    /// </summary>
    /// <example>
    ///     If property contains next pairs:
    ///     <code>[{'A':'B'},{'C':'D'}]</code>
    ///     The written headers will be:<br />
    ///     "A=B C=D"
    /// </example>
    [BlockCodeDataBlockMetaData(EBlockCodeDataBlockType.HeadersProperty)]
    public DataBlockHeaders? DataBlockHeaders { get; set; } = [];
}

/// <summary>
///     The data block headers.
/// </summary>
[PublicAPI]
public sealed class DataBlockHeaders : IReadOnlyDictionary<DataBlockHeaderKey, DataBlockHeaderValue>,
    IEquatable<DataBlockHeaders>
{
    private readonly FrozenDictionary<DataBlockHeaderKey, DataBlockHeaderValue> _internal;

    /// <summary>
    ///     Initiates the new instance of <see cref="DataBlockHeaders" />.
    /// </summary>
    /// <param name="pairs">The key value pairs to be headers.</param>
    public DataBlockHeaders(KeyValuePair<DataBlockHeaderKey, DataBlockHeaderValue>[] pairs)
    {
        _internal = pairs.ToFrozenDictionary(x => x.Key, x => x.Value);
    }

    /// <summary>
    ///     Initiates the new instance of <see cref="DataBlockHeaders" />.
    /// </summary>
    /// <param name="pairs">The key value pairs to be headers.</param>
    public DataBlockHeaders(IReadOnlyDictionary<DataBlockHeaderKey, DataBlockHeaderValue> pairs)
    {
        _internal = pairs.ToFrozenDictionary(x => x.Key, x => x.Value);
    }

    /// <summary>
    ///     Initiates the new instance of <see cref="DataBlockHeaders" />.
    /// </summary>
    /// <param name="pairs">The pairs.</param>
    public DataBlockHeaders(params ValueTuple<DataBlockHeaderKey, DataBlockHeaderValue>[] pairs)
    {
        _internal = pairs.ToFrozenDictionary(x => x.Item1, x => x.Item2);
    }

    /// <inheritdoc />
    public bool Equals(DataBlockHeaders? other)
    {
        return other is not null &&
               _internal.Count == other._internal.Count &&
               _internal.All(x => other._internal.TryGetValue(x.Key, out var value)
                                  && value == x.Value);
    }

    /// <inheritdoc />
    public IEnumerator<KeyValuePair<DataBlockHeaderKey, DataBlockHeaderValue>> GetEnumerator()
    {
        return _internal.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    /// <inheritdoc />
    public int Count => _internal.Count;

    /// <inheritdoc />
    public bool ContainsKey(DataBlockHeaderKey key)
    {
        return _internal.ContainsKey(key);
    }

    /// <inheritdoc />
    public bool TryGetValue(DataBlockHeaderKey key, out DataBlockHeaderValue value)
    {
        return _internal.TryGetValue(key, out value);
    }

    /// <inheritdoc />
    public DataBlockHeaderValue this[DataBlockHeaderKey key] => _internal[key];

    /// <inheritdoc />
    public IEnumerable<DataBlockHeaderKey> Keys => _internal.Keys;

    /// <inheritdoc />
    public IEnumerable<DataBlockHeaderValue> Values => _internal.Values;

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return Equals(obj as DataBlockHeaders);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return _internal.GetHashCode();
    }
}