using AwesomeAssertions;
using Flurl.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartHome.BlockCode.AspNetCore.Client;
using SmartHome.BlockCode.AspNetCore.Integration.Tests.TestServer.Controllers;
using SmartHome.BlockCode.AspNetCore.Models;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.AspNetCore.Integration.Tests;

public class BlockCodeAspNetCoreTests : TestBase
{
    [Test]
    public async Task When_CheckServer_With_Result_Ok()
    {
        // ACT:
        var response = await Context.ServiceClient
            .Request()
            .AppendPathSegments("some")
            .GetAsync();

        // ASSERT:
        response.StatusCode.Should().Be(StatusCodes.Status200OK);
        var content = await response.GetStringAsync();
        content.Should().NotBeNullOrEmpty();
    }

    [Test]
    public async Task When_CheckServer_With_AnyControllerRoute_Result_Ok()
    {
        // ACT:
        var response = await Context.ServiceClient
            .Request()
            .AppendPathSegments("any", "some")
            .GetAsync();

        // ASSERT:
        response.StatusCode.Should().Be(StatusCodes.Status200OK);
        var content = await response.GetStringAsync();
        content.Should().NotBeNullOrEmpty();
    }

    [Test]
    public async Task When_CheckServer_With_BlockCodeControllerRoute_Result_Ok()
    {
        // ACT:
        var response = await Context.ServiceClient
            .Request()
            .AppendPathSegments("block-code", "some")
            .GetAsync();

        // ASSERT:
        response.StatusCode.Should().Be(StatusCodes.Status200OK);
        var content = await response.GetStringAsync();
        content.Should().NotBeNullOrEmpty();
    }

    [Test]
    public async Task When_PostJson_With_JsonResult_Result_Received()
    {
        // ARRANGE:
        var request = new JsonRequest
        {
            Str = "Hello world!"
        };

        // ACT:
        var response = await Context.ServiceClient
            .Request()
            .AppendPathSegments("any", "body")
            .PostJsonAsync(request);

        // ASSERT:
        response.StatusCode.Should().Be(StatusCodes.Status200OK);
        var content = await response.GetJsonAsync<JsonResponse>();
        content.Should().NotBeNull();
        content.Str.Should().Be(request.Str);
    }

    [Test]
    public async Task When_PostBlockCode_With_BlockCodeResult_Result_Received()
    {
        // ARRANGE:
        var request = new BlockCodeRequest
        {
            Str = "Hello world!"
        };

        // ACT:
        var response = await Context.ServiceClient
            .Request()
            .AppendPathSegments("block-code", "body")
            .WithBlockCodeContent(request)
            .PostBlockCodeAsync();

        // ASSERT:
        response.StatusCode.Should().Be(StatusCodes.Status200OK);
        var content = await response.GetBlockCodeAsync<BlockCodeResponse>();
        content.Should().NotBeNull();
        content.Str.Should().Be(request.Str);
    }

    [Test]
    public async Task When_PostBlockCodeNullable_With_BlockCodeResult_Result_Received()
    {
        // ARRANGE:

        // ACT:
        var response = await Context.ServiceClient
            .Request()
            .AppendPathSegments("block-code", "body/nullable")
            .PostBlockCodeAsync();

        // ASSERT:
        response.StatusCode.Should().Be(StatusCodes.Status200OK);
        var content = await response.GetBlockCodeAsync<BlockCodeResponse>();
        content.Should().NotBeNull();
        content.Str.Should().Be(new BlockCodeBytes("no"));
    }

    [Test]
    public async Task When_GetBlockCodeProblem_With_BlockCodeResult_Result_Received()
    {
        // ACT:
        var response = await Context.ServiceClient
            .Request()
            .AppendPathSegments("block-code", "problems")
            .GetBlockCodeAsync();

        // ASSERT:
        response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        var content = await response.GetBlockCodeAsync<BlockCodeProblemDetails>();
        content.Should().NotBeNull();
        content.Title.Should().NotBe(new BlockCodeBytes());
    }

    [Test]
    public async Task When_GetBlockCodeException_With_BlockCodeResult_Result_Received()
    {
        // ACT:
        var response = await Context.ServiceClient
            .Request()
            .AppendPathSegments("block-code", "ex")
            .GetBlockCodeAsync();

        // ASSERT:
        response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        var content = await response.GetBlockCodeAsync<BlockCodeProblemDetails>();
        content.Should().NotBeNull();
        content.Detail.Should().Be(new BlockCodeBytes("This is an exception"));
    }

    [Test]
    public async Task When_GetBlockCodeNotFound_With_BlockCodeResult_Result_Received()
    {
        // ACT:
        var response = await Context.ServiceClient
            .Request()
            .AppendPathSegments("block-code", "not-found")
            .GetBlockCodeAsync();

        // ASSERT:
        response.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        var content = await response.GetBlockCodeAsync<BlockCodeResponse>();
        content.Should().NotBeNull();
        content.Str.Should().Be(new BlockCodeBytes("Not found!"));
    }

    [Test]
    public async Task When_JsonProblem_With_BlockCodeResult_Result_Received()
    {
        // ACT:
        var response = await Context.ServiceClient
            .Request()
            .AppendPathSegments("any", "problems")
            .GetAsync();

        // ASSERT:
        response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        var content = await response.GetJsonAsync<ProblemDetails>();
        content.Should().NotBeNull();
    }

    [Test]
    public async Task When_JsonException_With_BlockCodeResult_Result_Received()
    {
        // ACT:
        var response = await Context.ServiceClient
            .Request()
            .AppendPathSegments("any", "ex")
            .GetAsync();

        // ASSERT:
        response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        var content = await response.GetJsonAsync<ProblemDetails>();
        content.Should().NotBeNull();
        content.Detail.Should().Be("This is an exception");
    }

    [Test]
    public async Task When_JsonNotFound_With_BlockCodeResult_Result_Received()
    {
        // ACT:
        var response = await Context.ServiceClient
            .Request()
            .AppendPathSegments("any", "not-found")
            .GetAsync();

        // ASSERT:
        response.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        var content = await response.GetJsonAsync<JsonResponse>();
        content.Should().NotBeNull();
        content.Str.Should().Be("Not found!");
    }
}