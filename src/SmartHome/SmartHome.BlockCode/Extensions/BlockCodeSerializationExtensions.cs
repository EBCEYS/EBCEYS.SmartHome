using System.Diagnostics.CodeAnalysis;
using System.Text;
using JetBrains.Annotations;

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
        public byte[] SerializeAsBytes(Type type, object obj)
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
        public byte[] SerializeAsBytes<T>([DisallowNull] T obj)
        {
            return serializer.SerializeAsBytes(typeof(T), obj);
        }

        /// <summary>
        ///     Serializes the <paramref name="obj" /> with specified <paramref name="type" /> as ASCII string.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <param name="obj">The object to be serialized.</param>
        /// <returns>The ASCII string.</returns>
        public string SerializeAsString(Type type, object obj)
        {
            return Encoding.ASCII.GetString(serializer.SerializeAsBytes(type, obj));
        }

        /// <summary>
        ///     Serializes the <paramref name="obj" /> with specified <typeparamref name="T" /> as ASCII string.
        /// </summary>
        /// <param name="obj">The object to be serialized.</param>
        /// <returns>The ASCII string.</returns>
        public string SerializeAsString<T>([DisallowNull] T obj)
        {
            return Encoding.ASCII.GetString(serializer.SerializeAsBytes(obj));
        }
    }
}