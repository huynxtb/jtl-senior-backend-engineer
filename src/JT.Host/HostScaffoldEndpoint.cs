using FastEndpoints;

namespace JT.Host;

internal sealed class HostScaffoldEndpoint : EndpointWithoutRequest
{
    public override void Configure()
    {
        Get("/_scaffold");
        AllowAnonymous();
    }

    public override Task HandleAsync(CancellationToken ct)
        => SendOkAsync(ct);
}
