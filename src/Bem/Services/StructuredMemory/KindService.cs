using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Bem.Core;
using Bem.Models.StructuredMemory.Kinds;
using Bem.Services.StructuredMemory.Kinds;

namespace Bem.Services.StructuredMemory;

/// <inheritdoc/>
public sealed class KindService : IKindService
{
    readonly Lazy<IKindServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IKindServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IBemClient _client;

    /// <inheritdoc/>
    public IKindService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new KindService(this._client.WithOptions(modifier));
    }

    public KindService(IBemClient client)
    {
        _client = client;

        _withRawResponse = new(() => new KindServiceWithRawResponse(client.WithRawResponse));
        _versions = new(() => new VersionService(client));
    }

    readonly Lazy<IVersionService> _versions;
    public IVersionService Versions
    {
        get { return _versions.Value; }
    }

    /// <inheritdoc/>
    public async Task<MemoryKind> Create(
        KindCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Create(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<KindListPage> List(
        KindListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class KindServiceWithRawResponse : IKindServiceWithRawResponse
{
    readonly IBemClientWithRawResponse _client;

    /// <inheritdoc/>
    public IKindServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new KindServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public KindServiceWithRawResponse(IBemClientWithRawResponse client)
    {
        _client = client;

        _versions = new(() => new VersionServiceWithRawResponse(client));
    }

    readonly Lazy<IVersionServiceWithRawResponse> _versions;
    public IVersionServiceWithRawResponse Versions
    {
        get { return _versions.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<MemoryKind>> Create(
        KindCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        HttpRequest<KindCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var memoryKind = await response
                    .Deserialize<MemoryKind>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    memoryKind.Validate();
                }
                return memoryKind;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<KindListPage>> List(
        KindListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<KindListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var page = await response
                    .Deserialize<KindListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new KindListPage(this, parameters, page);
            }
        );
    }
}
