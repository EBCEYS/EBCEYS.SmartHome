using Flurl.Http;
using JetBrains.Annotations;
using SmartHome.BlockCode.AspNetCore.Formatters;
using SmartHome.BlockCode.Extensions;

namespace SmartHome.BlockCode.AspNetCore.Client;

/// <summary>
///     The extensions for <see cref="BlockCodeContent" />.
/// </summary>
[PublicAPI]
public static class BlockCodeContentExtensions
{
    extension(IFlurlRequest req)
    {
        /// <summary>
        ///     Specifies the block-code content for the request.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="type">The value type.</param>
        /// <param name="serializer">The serializer.</param>
        /// <returns>The same request.</returns>
        public IFlurlRequest WithBlockCodeContent(object value, Type type, IBlockCodeSerializer? serializer = null)
        {
            req.Content = BlockCodeContent.Create(value, type, serializer);
            return req.WithBlockCodeContentType();
        }

        /// <summary>
        ///     Specifies the block-code content for the request.
        /// </summary>
        /// <param name="value">The value to include at content.</param>
        /// <param name="serializer">The serializer.</param>
        /// <typeparam name="T"></typeparam>
        /// <returns>The same request.</returns>
        public IFlurlRequest WithBlockCodeContent<T>(T value, IBlockCodeSerializer? serializer = null) where T : notnull
        {
            req.Content = BlockCodeContent<T>.Create(value, serializer);
            return req.WithBlockCodeContentType();
        }

        /// <summary>
        ///     Specifies that request content type is block-code.
        /// </summary>
        /// <returns>The same request.</returns>
        public IFlurlRequest WithBlockCodeContentType()
        {
            return req
                .WithHeader("Content-Type", BlockCodeMediaTypeHeaders.ApplicationBlockCode);
        }

        /// <summary>
        ///     Specifies that request accept header is block-code.
        /// </summary>
        /// <returns>The same request.</returns>
        public IFlurlRequest WithBlockCodeAccept()
        {
            return req
                .WithHeader("Accept", BlockCodeMediaTypeHeaders.ApplicationBlockCode);
        }
    }

    extension(IFlurlResponse res)
    {
        /// <summary>
        ///     Gets the block-code content from the response.
        /// </summary>
        /// <param name="type">The value type.</param>
        /// <param name="serializer">The serializer.</param>
        /// <returns>The block-code content.</returns>
        public async Task<object?> GetBlockCodeAsync(Type type, IBlockCodeSerializer? serializer = null)
        {
            await using var content = await res.GetStreamAsync();
            return (serializer ?? BlockCodeSerializer.Instance).Deserialize(content, type);
        }

        /// <summary>
        ///     Gets the block-code content from the response.
        /// </summary>
        /// <param name="serializer">The serializer.</param>
        /// <typeparam name="T"></typeparam>
        /// <returns>The block-code content.</returns>
        public async Task<T?> GetBlockCodeAsync<T>(IBlockCodeSerializer? serializer = null) where T : notnull
        {
            await using var content = await res.GetStreamAsync();
            return (serializer ?? BlockCodeSerializer.Instance).Deserialize<T>(content);
        }
    }
}

/// <summary>
///     The <see cref="IFlurlRequest" /> extensions for sending requests with block-code content.
/// </summary>
[PublicAPI]
public static class FlurlRequestSendExtensions
{
    extension(IFlurlRequest req)
    {
        /// <summary>
        ///     Sends a POST request with block-code content.
        /// </summary>
        /// <param name="completionOption">The completion option.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The response.</returns>
        public Task<IFlurlResponse> PostBlockCodeAsync(
            HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead,
            CancellationToken cancellationToken = default)
        {
            return req.WithBlockCodeAccept().PostAsync(req.Content, completionOption, cancellationToken);
        }

        /// <summary>
        ///     Sends a GET request with block-code content type.
        /// </summary>
        /// <param name="completionOption">The completion option.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The response.</returns>
        public Task<IFlurlResponse> GetBlockCodeAsync(
            HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead,
            CancellationToken cancellationToken = default)
        {
            return req.WithBlockCodeAccept().GetAsync(completionOption, cancellationToken);
        }

        /// <summary>
        ///     Sends a PUT request with block-code content.
        /// </summary>
        /// <param name="completionOption">The completion option.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The response.</returns>
        public Task<IFlurlResponse> PutBlockCodeAsync(
            HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead,
            CancellationToken cancellationToken = default)
        {
            return req.WithBlockCodeAccept().PutAsync(req.Content, completionOption, cancellationToken);
        }

        /// <summary>
        ///     Sends a DELETE request with block-code content type.
        /// </summary>
        /// <param name="completionOption">The completion option.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The response.</returns>
        public Task<IFlurlResponse> DeleteBlockCodeAsync(
            HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead,
            CancellationToken cancellationToken = default)
        {
            return req.WithBlockCodeAccept().DeleteAsync(completionOption, cancellationToken);
        }

        /// <summary>
        ///     Sends a PATCH request with block-code content.
        /// </summary>
        /// <param name="completionOption">The completion option.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The response.</returns>
        public Task<IFlurlResponse> PatchBlockCodeAsync(
            HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead,
            CancellationToken cancellationToken = default)
        {
            return req.WithBlockCodeAccept().PatchAsync(req.Content, completionOption, cancellationToken);
        }

        /// <summary>
        ///     Sends a HEAD request with block-code content type.
        /// </summary>
        /// <param name="completionOption">The completion option.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The response.</returns>
        public Task<IFlurlResponse> HeadBlockCodeAsync(
            HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead,
            CancellationToken cancellationToken = default)
        {
            return req.WithBlockCodeAccept().HeadAsync(completionOption, cancellationToken);
        }
    }
}