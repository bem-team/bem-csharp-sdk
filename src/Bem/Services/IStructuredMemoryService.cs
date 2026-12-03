using System;
using Bem.Core;
using StructuredMemory = Bem.Services.StructuredMemory;

namespace Bem.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IStructuredMemoryService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IStructuredMemoryServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IStructuredMemoryService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    StructuredMemory::IBucketService Buckets { get; }

    StructuredMemory::IKindService Kinds { get; }

    StructuredMemory::IEntryService Entries { get; }
}

/// <summary>
/// A view of <see cref="IStructuredMemoryService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IStructuredMemoryServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IStructuredMemoryServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    );

    StructuredMemory::IBucketServiceWithRawResponse Buckets { get; }

    StructuredMemory::IKindServiceWithRawResponse Kinds { get; }

    StructuredMemory::IEntryServiceWithRawResponse Entries { get; }
}
