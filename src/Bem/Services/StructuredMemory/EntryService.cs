using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Bem.Core;
using Bem.Exceptions;
using Bem.Models.StructuredMemory.Entries;

namespace Bem.Services.StructuredMemory;

/// <inheritdoc/>
public sealed class EntryService : IEntryService
{
    readonly Lazy<IEntryServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IEntryServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IBemClient _client;

    /// <inheritdoc/>
    public IEntryService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new EntryService(this._client.WithOptions(modifier));
    }

    public EntryService(IBemClient client)
    {
        _client = client;

        _withRawResponse = new(() => new EntryServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<MemoryEntry> Create(
        EntryCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Create(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<MemoryEntry> Create(
        string bucketKey,
        EntryCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(parameters with { BucketKey = bucketKey }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<MemoryEntry> Retrieve(
        EntryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Retrieve(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<MemoryEntry> Retrieve(
        string entryKey,
        EntryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { EntryKey = entryKey }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<EntryListPage> List(
        EntryListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<EntryListPage> List(
        string kindName,
        EntryListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.List(parameters with { KindName = kindName }, cancellationToken);
    }

    /// <inheritdoc/>
    public Task Delete(EntryDeleteParams parameters, CancellationToken cancellationToken = default)
    {
        return this.WithRawResponse.Delete(parameters, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task Delete(
        string entryKey,
        EntryDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        await this.Delete(parameters with { EntryKey = entryKey }, cancellationToken)
            .ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class EntryServiceWithRawResponse : IEntryServiceWithRawResponse
{
    readonly IBemClientWithRawResponse _client;

    /// <inheritdoc/>
    public IEntryServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new EntryServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public EntryServiceWithRawResponse(IBemClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<MemoryEntry>> Create(
        EntryCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.BucketKey == null)
        {
            throw new BemInvalidDataException("'parameters.BucketKey' cannot be null");
        }

        HttpRequest<EntryCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var memoryEntry = await response
                    .Deserialize<MemoryEntry>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    memoryEntry.Validate();
                }
                return memoryEntry;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<MemoryEntry>> Create(
        string bucketKey,
        EntryCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(parameters with { BucketKey = bucketKey }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<MemoryEntry>> Retrieve(
        EntryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.EntryKey == null)
        {
            throw new BemInvalidDataException("'parameters.EntryKey' cannot be null");
        }

        HttpRequest<EntryRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var memoryEntry = await response
                    .Deserialize<MemoryEntry>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    memoryEntry.Validate();
                }
                return memoryEntry;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<MemoryEntry>> Retrieve(
        string entryKey,
        EntryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { EntryKey = entryKey }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<EntryListPage>> List(
        EntryListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.KindName == null)
        {
            throw new BemInvalidDataException("'parameters.KindName' cannot be null");
        }

        HttpRequest<EntryListParams> request = new()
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
                    .Deserialize<EntryListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new EntryListPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<EntryListPage>> List(
        string kindName,
        EntryListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.List(parameters with { KindName = kindName }, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Delete(
        EntryDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.EntryKey == null)
        {
            throw new BemInvalidDataException("'parameters.EntryKey' cannot be null");
        }

        HttpRequest<EntryDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
        };
        return this._client.Execute(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Delete(
        string entryKey,
        EntryDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Delete(parameters with { EntryKey = entryKey }, cancellationToken);
    }
}
