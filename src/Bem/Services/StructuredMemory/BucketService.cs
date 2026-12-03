using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Bem.Core;
using Bem.Exceptions;
using Bem.Models.StructuredMemory.Buckets;

namespace Bem.Services.StructuredMemory;

/// <inheritdoc/>
public sealed class BucketService : IBucketService
{
    readonly Lazy<IBucketServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IBucketServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IBemClient _client;

    /// <inheritdoc/>
    public IBucketService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BucketService(this._client.WithOptions(modifier));
    }

    public BucketService(IBemClient client)
    {
        _client = client;

        _withRawResponse = new(() => new BucketServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<MemoryBucket> Create(
        BucketCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Create(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<MemoryBucket> Retrieve(
        BucketRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Retrieve(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<MemoryBucket> Retrieve(
        string bucketKey,
        BucketRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { BucketKey = bucketKey }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BucketListPage> List(
        BucketListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task Delete(BucketDeleteParams parameters, CancellationToken cancellationToken = default)
    {
        return this.WithRawResponse.Delete(parameters, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task Delete(
        string bucketKey,
        BucketDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        await this.Delete(parameters with { BucketKey = bucketKey }, cancellationToken)
            .ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class BucketServiceWithRawResponse : IBucketServiceWithRawResponse
{
    readonly IBemClientWithRawResponse _client;

    /// <inheritdoc/>
    public IBucketServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BucketServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public BucketServiceWithRawResponse(IBemClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<MemoryBucket>> Create(
        BucketCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        HttpRequest<BucketCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var memoryBucket = await response
                    .Deserialize<MemoryBucket>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    memoryBucket.Validate();
                }
                return memoryBucket;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<MemoryBucket>> Retrieve(
        BucketRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.BucketKey == null)
        {
            throw new BemInvalidDataException("'parameters.BucketKey' cannot be null");
        }

        HttpRequest<BucketRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var memoryBucket = await response
                    .Deserialize<MemoryBucket>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    memoryBucket.Validate();
                }
                return memoryBucket;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<MemoryBucket>> Retrieve(
        string bucketKey,
        BucketRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { BucketKey = bucketKey }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BucketListPage>> List(
        BucketListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<BucketListParams> request = new()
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
                    .Deserialize<BucketListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new BucketListPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Delete(
        BucketDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.BucketKey == null)
        {
            throw new BemInvalidDataException("'parameters.BucketKey' cannot be null");
        }

        HttpRequest<BucketDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
        };
        return this._client.Execute(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Delete(
        string bucketKey,
        BucketDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(parameters with { BucketKey = bucketKey }, cancellationToken);
    }
}
