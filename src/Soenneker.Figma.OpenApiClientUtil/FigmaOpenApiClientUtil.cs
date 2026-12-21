using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Figma.HttpClients.Abstract;
using Soenneker.Figma.OpenApiClientUtil.Abstract;
using Soenneker.Figma.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Figma.OpenApiClientUtil;

/// <inheritdoc cref="IFigmaOpenApiClientUtil" />
public sealed class FigmaOpenApiClientUtil : IFigmaOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<FigmaOpenApiClient> _client;

    public FigmaOpenApiClientUtil(IFigmaOpenApiHttpClient httpClientUtil, IConfiguration configuration)
    {
        _client = new AsyncSingleton<FigmaOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (IFigmaOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider,
                httpClient: httpClient);

            return new FigmaOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<FigmaOpenApiClient> Get(CancellationToken cancellationToken = default)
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
