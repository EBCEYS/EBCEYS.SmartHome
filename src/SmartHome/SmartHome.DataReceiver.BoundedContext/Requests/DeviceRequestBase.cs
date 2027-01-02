using JetBrains.Annotations;
using Microsoft.AspNetCore.Mvc;

namespace SmartHome.DataReceiver.BoundedContext.Requests;

/// <summary>
///     The device request base.
/// </summary>
/// <typeparam name="TBody">The body.</typeparam>
[PublicAPI]
public sealed record DeviceRequestBase<TBody>
{
    /// <summary>
    ///     The body.
    /// </summary>
    [FromBody]
    public required TBody Body { get; set; }
}