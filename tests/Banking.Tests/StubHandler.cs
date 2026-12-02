using System.Text;

namespace Banking.Tests;

internal sealed class StubHandler(Func<HttpResponseMessage> responseFactory) : HttpMessageHandler
{
    public HttpMethod? Method { get; private set; }
    public string? Path { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Method = request.Method;
        Path = request.RequestUri?.AbsolutePath;
        return Task.FromResult(responseFactory());
    }
}

internal sealed class TrackingContent(string content) : StringContent(content, Encoding.UTF8, "application/json")
{
    public bool Disposed { get; private set; }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            Disposed = true;
        base.Dispose(disposing);
    }
}
