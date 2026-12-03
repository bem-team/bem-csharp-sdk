using System;
using Bem.Core;
using StructuredMemory = Bem.Services.StructuredMemory;

namespace Bem.Services;

/// <inheritdoc/>
public sealed class StructuredMemoryService : IStructuredMemoryService
{
    readonly Lazy<IStructuredMemoryServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IStructuredMemoryServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IBemClient _client;

    /// <inheritdoc/>
    public IStructuredMemoryService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new StructuredMemoryService(this._client.WithOptions(modifier));
    }

    public StructuredMemoryService(IBemClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new StructuredMemoryServiceWithRawResponse(client.WithRawResponse)
        );
        _buckets = new(() => new StructuredMemory::BucketService(client));
        _kinds = new(() => new StructuredMemory::KindService(client));
        _entries = new(() => new StructuredMemory::EntryService(client));
    }

    readonly Lazy<StructuredMemory::IBucketService> _buckets;
    public StructuredMemory::IBucketService Buckets
    {
        get { return _buckets.Value; }
    }

    readonly Lazy<StructuredMemory::IKindService> _kinds;
    public StructuredMemory::IKindService Kinds
    {
        get { return _kinds.Value; }
    }

    readonly Lazy<StructuredMemory::IEntryService> _entries;
    public StructuredMemory::IEntryService Entries
    {
        get { return _entries.Value; }
    }
}

/// <inheritdoc/>
public sealed class StructuredMemoryServiceWithRawResponse : IStructuredMemoryServiceWithRawResponse
{
    readonly IBemClientWithRawResponse _client;

    /// <inheritdoc/>
    public IStructuredMemoryServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new StructuredMemoryServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public StructuredMemoryServiceWithRawResponse(IBemClientWithRawResponse client)
    {
        _client = client;

        _buckets = new(() => new StructuredMemory::BucketServiceWithRawResponse(client));
        _kinds = new(() => new StructuredMemory::KindServiceWithRawResponse(client));
        _entries = new(() => new StructuredMemory::EntryServiceWithRawResponse(client));
    }

    readonly Lazy<StructuredMemory::IBucketServiceWithRawResponse> _buckets;
    public StructuredMemory::IBucketServiceWithRawResponse Buckets
    {
        get { return _buckets.Value; }
    }

    readonly Lazy<StructuredMemory::IKindServiceWithRawResponse> _kinds;
    public StructuredMemory::IKindServiceWithRawResponse Kinds
    {
        get { return _kinds.Value; }
    }

    readonly Lazy<StructuredMemory::IEntryServiceWithRawResponse> _entries;
    public StructuredMemory::IEntryServiceWithRawResponse Entries
    {
        get { return _entries.Value; }
    }
}
