using Asp.Versioning;
using JetBrains.Annotations;
using Microsoft.AspNetCore.Mvc;
using SmartHome.BlockCode.AspNetCore.Models;
using SmartHome.DataReceiver.BoundedContext.Requests;
using SmartHome.DataReceiver.BoundedContext.Responses;

namespace SmartHome.DataReceiver.Controllers;

/// <summary>
///     The device controller.
/// </summary>
[ApiController]
[PublicAPI]
[ApiVersion("1.0")]
public sealed class DeviceController : ControllerBase
{
    /// <summary>
    ///     Posts device data.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <response code="200">Ok</response>
    /// <response code="200">BadRequest</response>
    [HttpPost("data")]
    [ProducesResponseType<DataReceiveResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<BlockCodeProblemDetails>(StatusCodes.Status400BadRequest)]
    public Task<IActionResult> PostDataAsync(DeviceRequestBase<DataReceiveRequest> request)
    {
        return Task.FromResult<IActionResult>(Ok(new DataReceiveResponse
        {
            Command = new CommandExistBlock()
        }));
    }
}