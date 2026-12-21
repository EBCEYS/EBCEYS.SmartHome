using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;
using SmartHome.BlockCode.Types;

namespace SmartHome.BlockCode.Extensions;

/// <summary>
///     The block-code serialization extensions.
/// </summary>
[PublicAPI]
public static class BlockCodeSerializationExtensions
{
    /// <summary>
    ///     The <see cref="IBlockCodeSerializer" /> extensions.
    /// </summary>
    /// <param name="serializer">The serializer instance.</param>
    extension(IBlockCodeSerializer serializer)
    {
        /// <summary>
        ///     Serializes <paramref name="obj" /> to <paramref name="target" />.
        /// </summary>
        /// <param name="target">The target.</param>
        /// <param name="obj">The object to be serialized.</param>
        /// <typeparam name="T">The serialization object type.</typeparam>
        /// <returns>The num of serialized bytes.</returns>
        public int Serialize<T>(Stream target, [DisallowNull] T obj)
        {
            return serializer.Serialize(target, typeof(T), obj);
        }

        /// <summary>
        ///     Serializes the <paramref name="obj" /> with specified <paramref name="type" /> as ASCII bytes array.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <param name="obj">The object to be serialized.</param>
        /// <returns>The ASCII bytes.</returns>
        public byte[] SerializeToBytes(Type type, object obj)
        {
            using var ms = new MemoryStream();

            serializer.Serialize(ms, type, obj);

            return ms.ToArray();
        }

        /// <summary>
        ///     Serializes the <paramref name="obj" /> with specified <typeparamref name="T" /> as ASCII bytes array.
        /// </summary>
        /// <param name="obj">The object to be serialized.</param>
        /// <returns>The ASCII bytes.</returns>
        public byte[] SerializeToBytes<T>([DisallowNull] T obj)
        {
            return serializer.SerializeToBytes(typeof(T), obj);
        }

        /// <summary>
        ///     Serializes the <paramref name="obj" /> with specified <paramref name="type" /> as ASCII string.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <param name="obj">The object to be serialized.</param>
        /// <returns>The ASCII string.</returns>
        public string SerializeToString(Type type, object obj)
        {
            return BlockCodeCulture.Encoding.GetString(serializer.SerializeToBytes(type, obj));
        }

        /// <summary>
        ///     Serializes the <paramref name="obj" /> with specified <typeparamref name="T" /> as ASCII string.
        /// </summary>
        /// <param name="obj">The object to be serialized.</param>
        /// <returns>The ASCII string.</returns>
        public string SerializeToString<T>([DisallowNull] T obj)
        {
            return BlockCodeCulture.Encoding.GetString(serializer.SerializeToBytes(obj));
        }

        /// <summary>
        ///     Deserializes the <paramref name="source" /> to <typeparamref name="T" />.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <typeparam name="T">The expected result type.</typeparam>
        /// <returns>The new instance of <typeparamref name="T" />.</returns>
        public T? Deserialize<T>(Stream source)
        {
            return (T?)serializer.Deserialize(source, typeof(T));
        }

        /// <summary>
        ///     Deserealizes the <paramref name="source" /> to a new instance of <paramref name="type" />.
        /// </summary>
        /// <param name="source">The source ASCII bytes.</param>
        /// <param name="type">The type.</param>
        /// <returns>The new instance of <paramref name="type" />.</returns>
        public object? Deserialize(byte[] source, Type type)
        {
            using var ms = new MemoryStream(source);
            return serializer.Deserialize(ms, type);
        }

        /// <summary>
        ///     Deserializes the <paramref name="source" /> to <typeparamref name="T" />.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <typeparam name="T">The expected result type.</typeparam>
        /// <returns>The new instance of <typeparamref name="T" />.</returns>
        public T? Deserialize<T>(byte[] source)
        {
            return (T?)serializer.Deserialize(source, typeof(T));
        }

        /// <summary>
        ///     Deserealizes the <paramref name="source" /> to a new instance of <paramref name="type" />.
        /// </summary>
        /// <param name="source">The source ASCII bytes.</param>
        /// <param name="type">The type.</param>
        /// <returns>The new instance of <paramref name="type" />.</returns>
        public object? Deserialize(string source, Type type)
        {
            return serializer.Deserialize(BlockCodeCulture.Encoding.GetBytes(source), type);
        }

        /// <summary>
        ///     Deserializes the <paramref name="source" /> to <typeparamref name="T" />.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <typeparam name="T">The expected result type.</typeparam>
        /// <returns>The new instance of <typeparamref name="T" />.</returns>
        public T? Deserialize<T>(string source)
        {
            return serializer.Deserialize<T>(BlockCodeCulture.Encoding.GetBytes(source));
        }
    }
}