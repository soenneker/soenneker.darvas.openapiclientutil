using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Darvas.HttpClients.Abstract;
using Soenneker.Darvas.OpenApiClientUtil.Abstract;
using Soenneker.Darvas.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Darvas.OpenApiClientUtil;

public sealed class DarvasOpenApiClientUtil : IDarvasOpenApiClientUtil
{
    private readonly AsyncSingleton<DarvasOpenApiClient> _client;

    public DarvasOpenApiClientUtil(IDarvasOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<DarvasOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new DarvasOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<DarvasOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}

