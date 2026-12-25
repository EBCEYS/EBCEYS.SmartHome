using JetBrains.Annotations;
using Microsoft.AspNetCore.Mvc;
using SmartHome.BlockCode.Attributes;
using SmartHome.BlockCode.Types;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.AspNetCore.Models;

/// <summary>
///     The block-code problem details.
/// </summary>
[PublicAPI]
public sealed record BlockCodeProblemDetails
{
    /// <inheritdoc cref="ProblemDetails.Type" />
    [BlockCodePropertyName("type")]
    public BlockCodeBytes Type { get; set; }

    /// <inheritdoc cref="ProblemDetails.Title" />
    [BlockCodePropertyName("tit")]
    public BlockCodeBytes Title { get; set; }

    /// <inheritdoc cref="ProblemDetails.Status" />
    [BlockCodePropertyName("stat")]
    public BlockCodeNumber Status { get; set; }

    /// <inheritdoc cref="ProblemDetails.Detail" />
    [BlockCodePropertyName("det")]
    public BlockCodeBytes Detail { get; set; }

    /// <inheritdoc cref="ProblemDetails.Instance" />
    [BlockCodePropertyName("inst")]
    public BlockCodeBytes Instance { get; set; }

    /// <inheritdoc cref="ProblemDetails.Extensions" />
    [BlockCodePropertyName("exts")]
    public BlockCodeProblemDetailsExtensions Extensions { get; set; } = new();

    /// <summary>
    ///     Casts the <paramref name="problemDetails" /> to <see cref="BlockCodeProblemDetails" />.
    /// </summary>
    /// <param name="problemDetails">The source problem-details.</param>
    /// <returns>The new instance of <see cref="BlockCodeProblemDetails" />.</returns>
    /// <remarks><see cref="BlockCodeProblemDetailsExtensions.Data" /> should be specified additionaly.</remarks>
    public static implicit operator BlockCodeProblemDetails(ProblemDetails problemDetails)
    {
        var extensions = problemDetails.Extensions.Where(x => x.Key.Length > 0 && x.Value is string { Length: > 0 })
            .ToDictionary(x => x.Key[0], x => (x.Value as string)![0]);
        return new BlockCodeProblemDetails
        {
            Type = problemDetails.Type,
            Title = problemDetails.Title,
            Status = problemDetails.Status,
            Detail = problemDetails.Detail,
            Instance = problemDetails.Instance,
            Extensions = new BlockCodeProblemDetailsExtensions
            {
                DataBlockHeaders = new DataBlockHeaders(extensions)
            }
        };
    }
}

/// <summary>
///     The block-code problem details extensions.
/// </summary>
[PublicAPI]
public sealed record BlockCodeProblemDetailsExtensions : BlockCodeDataBlockBase
{
    /// <summary>
    ///     The extensions' data.
    /// </summary>
    [BlockCodePropertyName("dat")]
    public BlockCodeBytes Data { get; set; }
}