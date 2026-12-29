using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SmartHome.BlockCode.AspNetCore.Attributes;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.AspNetCore.Integration.Tests.TestServer.Controllers;

[ApiController]
[Route("any")]
public class AnyController : Controller
{
    [HttpGet("some")]
    [BlockCodeConsumes]
    [BlockCodeProduces]
    public IActionResult Get()
    {
        return Ok(new BlockCodeResponse
        {
            Str = "Hello world!"
        });
    }

    [HttpPost("body")]
    public IActionResult Post([FromBody] [Required] JsonRequest value)
    {
        return Ok(new JsonResponse
        {
            Str = value.Str
        });
    }

    [HttpGet("ex")]
    public IActionResult GetException()
    {
        throw new InvalidOperationException("This is an exception");
    }

    [HttpGet("not-found")]
    public IActionResult GetNotFound()
    {
        return NotFound(new JsonResponse
        {
            Str = "Not found!"
        });
    }

    [HttpGet("problems")]
    public IActionResult GetProblems()
    {
        return Problem("This is a problem");
    }
}

[ApiController]
[Route("block-code")]
[BlockCodeConsumes]
[BlockCodeProduces]
public class BlockCodeController : Controller
{
    [HttpGet("some")]
    public IActionResult Get()
    {
        return Ok(new BlockCodeResponse
        {
            Str = "Hello world!"
        });
    }

    [HttpGet("problems")]
    public IActionResult GetProblems()
    {
        return Problem("This is a problem");
    }

    [HttpPost("body")]
    public IActionResult Post([FromBody] [Required] BlockCodeRequest value)
    {
        return Ok(new BlockCodeResponse
        {
            Str = value.Str
        });
    }

    [HttpPost("body/nullable")]
    public IActionResult PostNullable([FromBody] BlockCodeRequest? value)
    {
        return Ok(new BlockCodeResponse
        {
            Str = value?.Str ?? "no"
        });
    }

    [HttpGet("ex")]
    public IActionResult GetException()
    {
        throw new InvalidOperationException("This is an exception");
    }

    [HttpGet("not-found")]
    public IActionResult GetNotFound()
    {
        return NotFound(new BlockCodeResponse
        {
            Str = "Not found!"
        });
    }
}

public record BlockCodeResponse
{
    public BlockCodeBytes Str { get; init; }
}

public record BlockCodeRequest
{
    public BlockCodeBytes Str { get; init; } = default;
}

public record JsonRequest
{
    public string? Str { get; init; }
}

public record JsonResponse
{
    public string? Str { get; init; }
}