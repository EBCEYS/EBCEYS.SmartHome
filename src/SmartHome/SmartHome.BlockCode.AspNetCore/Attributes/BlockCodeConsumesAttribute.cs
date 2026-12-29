using JetBrains.Annotations;
using Microsoft.AspNetCore.Mvc;
using SmartHome.BlockCode.AspNetCore.Formatters;

namespace SmartHome.BlockCode.AspNetCore.Attributes;

/// <summary>
///     Indicates that the decorated class or method is a block-code endpoint.
/// </summary>
[PublicAPI]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class BlockCodeConsumesAttribute()
    : ConsumesAttribute(
        BlockCodeMediaTypeHeaders.ApplicationBlockCode.ToString(),
        BlockCodeMediaTypeHeaders.TextBlockCode.ToString());