using System.Net;

namespace Pokedex.Tests.Fakes;

public sealed class FakeHttpMessageHandler(HttpStatusCode statusCode, string? body = null) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = new HttpResponseMessage(statusCode)
        {
            Content = body is not null
                ? new StringContent(body, System.Text.Encoding.UTF8, "application/json")
                : new StringContent(string.Empty)
        };
        return Task.FromResult(response);
    }
}
