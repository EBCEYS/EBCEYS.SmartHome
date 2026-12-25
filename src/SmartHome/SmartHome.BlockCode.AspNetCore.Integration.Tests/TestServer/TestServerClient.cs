using Flurl.Http;
using Flurl.Http.Configuration;
using Flurl.Util;

namespace SmartHome.BlockCode.AspNetCore.Integration.Tests.TestServer;

public sealed class TestServerClient(IFlurlClientCache cache, string url)
{
    private readonly IFlurlClient _client = cache.GetOrAdd(nameof(TestServerClient));

    public IFlurlRequest Request()
    {
        return _client.Request(url, RoutesDictionary.BasePath)
            .BeforeCall(async c => { await LogRequestAsync(c.Request); })
            .AfterCall(async c => { await LogResponseAsync(c.Request, c.Response); })
            .AllowAnyHttpStatus();
    }

    private static async Task LogResponseAsync(IFlurlRequest request, IFlurlResponse response)
    {
        var format =
            $"RECEIVE {request.Verb} {request.Url} {response.StatusCode}\nHeaders:\n\t{FormatHeaders(response.Headers)}\nContent:\n\t{(await response.GetStringAsync())
                .ReplaceLineEndings("\n\t")}";
        TestContext.WriteLine(format);
    }

    private static async Task LogRequestAsync(IFlurlRequest request)
    {
        var format =
            $"SEND {request.Verb} {request.Url}\nHeaders:\n\t{FormatHeaders(request.Headers)}\nContent:\n\t{await LogContent()}";
        TestContext.WriteLine(format);
        return;

        async Task<string> LogContent()
        {
            if (request.Content != null)
            {
                return (await request.Content.ReadAsStringAsync())
                    .ReplaceLineEndings("\n\t");
            }

            return "<<no content>>";
        }
    }

    private static string FormatHeaders(IReadOnlyNameValueList<string> headers)
    {
        return string.Join("\n\t", headers.Select(h => $"{h.Name}: {h.Value}"));
    }

    private static string FormatHeaders(INameValueList<string> headers)
    {
        return string.Join("\n\t", headers.Select(h => $"{h.Name}: {h.Value}"));
    }
}