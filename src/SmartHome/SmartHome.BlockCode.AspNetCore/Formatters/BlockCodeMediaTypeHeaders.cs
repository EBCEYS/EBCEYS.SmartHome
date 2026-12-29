using JetBrains.Annotations;
using Microsoft.Net.Http.Headers;

namespace SmartHome.BlockCode.AspNetCore.Formatters;

/// <summary>
///     The block-code media type headers.
/// </summary>
[PublicAPI]
public static class BlockCodeMediaTypeHeaders
{
    /// <summary>
    ///     The block-code media type format.
    /// </summary>
    public const string Format = "block-code";

    /// <summary>
    ///     The application block-code media type header.
    /// </summary>
    public static MediaTypeHeaderValue ApplicationBlockCode { get; } =
        MediaTypeHeaderValue.Parse($"application/{Format}").CopyAsReadOnly();

    /// <summary>
    ///     The application problems block-code media type header.
    /// </summary>
    public static MediaTypeHeaderValue ApplicationProblemsBlockCode { get; } =
        MediaTypeHeaderValue.Parse($"application/problems+{Format}").CopyAsReadOnly();

    /// <summary>
    ///     The text block-code media type header.
    /// </summary>
    public static MediaTypeHeaderValue TextBlockCode { get; } =
        MediaTypeHeaderValue.Parse($"text/{Format}").CopyAsReadOnly();
}