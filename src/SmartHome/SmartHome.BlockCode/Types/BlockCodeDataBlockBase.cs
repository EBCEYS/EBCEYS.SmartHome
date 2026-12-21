using System.Collections;
using System.Collections.Frozen;
using JetBrains.Annotations;
using SmartHome.BlockCode.Attributes;

namespace SmartHome.BlockCode.Types;

/// <summary>
///     The code-block data block base class.
/// </summary>
[PublicAPI]
public abstract record BlockCodeDataBlockBase
{
    /// <summary>
    ///     The data type.
    /// </summary>
    [BlockCodeDataBlockMetaData(EBlockCodeDataBlockType.DataProperty)]
    public EBlockCodeDataType? DataType { get; set; }

    /// <summary>
    ///     The additional headers.
    /// </summary>
    /// <example>
    ///     If property contains next pairs:
    ///     <code>[{'A':'B'},{'C':'D'}]</code>
    ///     The written headers will be:<br />
    ///     "A=B C=D"
    /// </example>
    /// <remarks>The key 'T' or 't' are reserved by <see cref="DataType" />.</remarks>
    [BlockCodeDataBlockMetaData(EBlockCodeDataBlockType.HeadersProperty)]
    public DataBlockHeaders? AdditionalHeaders { get; set; } = [];
}

/// <summary>
///     The data block headers.
/// </summary>
[PublicAPI]
public sealed class DataBlockHeaders : IReadOnlyDictionary<char, char>
{
    private readonly FrozenDictionary<char, char> _internal;

    /// <summary>
    ///     Initiates the new instance of <see cref="DataBlockHeaders" />.
    /// </summary>
    /// <param name="pairs">The key value pairs to be headers.</param>
    /// <exception cref="InvalidOperationException">
    ///     If t or T ket presented in <paramref name="pairs" /> cause it's rezerved
    ///     for <see cref="BlockCodeDataBlockBase.DataType" />.
    /// </exception>
    public DataBlockHeaders(KeyValuePair<char, char>[] pairs)
    {
        _internal = pairs.ToFrozenDictionary(x => x.Key, x => x.Value);
        CheckDictOrThrow();
    }

    /// <summary>
    ///     Initiates the new instance of <see cref="DataBlockHeaders" />.
    /// </summary>
    /// <param name="pairs">The key value pairs to be headers.</param>
    /// <exception cref="InvalidOperationException">
    ///     If t or T ket presented in <paramref name="pairs" /> cause it's rezerved
    ///     for <see cref="BlockCodeDataBlockBase.DataType" />.
    /// </exception>
    public DataBlockHeaders(IReadOnlyDictionary<char, char> pairs)
    {
        _internal = pairs.ToFrozenDictionary(x => x.Key, x => x.Value);
        CheckDictOrThrow();
    }

    /// <summary>
    ///     Initiates the new instance of <see cref="DataBlockHeaders" />.
    /// </summary>
    /// <param name="pairs">The pairs.</param>
    /// <exception cref="InvalidOperationException">
    ///     If t or T ket presented in <paramref name="pairs" /> cause it's rezerved
    ///     for <see cref="BlockCodeDataBlockBase.DataType" />.
    /// </exception>
    public DataBlockHeaders(params ValueTuple<char, char>[] pairs)
    {
        _internal = pairs.ToFrozenDictionary(x => x.Item1, x => x.Item2);
        CheckDictOrThrow();
    }

    /// <inheritdoc />
    public IEnumerator<KeyValuePair<char, char>> GetEnumerator()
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
    public bool ContainsKey(char key)
    {
        return _internal.ContainsKey(key);
    }

    /// <inheritdoc />
    public bool TryGetValue(char key, out char value)
    {
        return _internal.TryGetValue(key, out value);
    }

    /// <inheritdoc />
    public char this[char key] => _internal[key];

    /// <inheritdoc />
    public IEnumerable<char> Keys => _internal.Keys;

    /// <inheritdoc />
    public IEnumerable<char> Values => _internal.Values;

    private void CheckDictOrThrow()
    {
        if (_internal.Keys.Any(x => BlockCodeCulture.IsDataTypeKey(x)))
        {
            throw new InvalidOperationException(
                $"The 'T' key is reserved for {nameof(BlockCodeDataBlockBase.DataType)}.");
        }
    }
}