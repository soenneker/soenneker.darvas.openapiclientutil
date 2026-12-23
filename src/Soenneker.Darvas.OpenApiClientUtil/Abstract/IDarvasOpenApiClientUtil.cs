using Soenneker.Darvas.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Darvas.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IDarvasOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the typed client.</summary>
    ValueTask<DarvasOpenApiClient> Get(CancellationToken cancellationToken = default);
}

