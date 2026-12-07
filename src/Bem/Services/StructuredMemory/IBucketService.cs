using System;
using System.Threading;
using System.Threading.Tasks;
using Bem.Core;
using Bem.Models.StructuredMemory.Buckets;

namespace Bem.Services.StructuredMemory;

/// <summary>
/// Structured Memory stores typed records, called entries, that a workflow can read
/// as context and write as results.
///
/// <para>- A **bucket** groups entries under a key you choose, such as one bucket
/// per   supplier (`supplier-1042`). - A **kind** names a category of entry, such
/// as `supplier-profile` or `invoice`.   Each kind has numbered versions. A version
/// fixes the JSON Schema that entry   `attributes` must match, and its file rule
/// says whether each entry holds one   file (a PDF or an image). - An **entry** is
/// identified by its bucket, its kind, and its key (`INV-2041`).   Entries are write-once:
/// to replace one, delete it and create it again.</para>
///
/// <para>A workflow uses memory through two function types. A `read_memory` node
/// sends the entries a call selects to an Extract as context. A `write_memory` node
/// saves the Extract output as a new entry and produces a `write_memory` event.
/// A call names what it reads and where it writes in its `memory` input, with Memory
/// URIs such as `bem://memory/buckets/supplier-1042?kind=invoice`.</para>
///
/// <para>Lists page by key: pass the last `key` (or `name` for kinds) of a page as
/// `startingAfter` to get the next page, or the first as `endingBefore` to get the
/// previous page. `limit` is 1 to 100, default 50.</para>
///
/// <para>A failed request returns a body such as `{"error": "memory bucket \"supplier-1042\"
/// not found", "code": "MEMORY_BUCKET_NOT_FOUND"}`. `MemoryErrorV3` lists the codes.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface IBucketService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IBucketServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBucketService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Create a Memory Bucket
    /// </summary>
    Task<MemoryBucket> Create(
        BucketCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a Memory Bucket
    /// </summary>
    Task<MemoryBucket> Retrieve(
        BucketRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BucketRetrieveParams, CancellationToken)"/>
    Task<MemoryBucket> Retrieve(
        string bucketKey,
        BucketRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List Memory Buckets
    /// </summary>
    Task<BucketListPage> List(
        BucketListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a bucket and every live entry in it. The bucket key becomes free for a
    /// new bucket.
    /// </summary>
    Task Delete(BucketDeleteParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Delete(BucketDeleteParams, CancellationToken)"/>
    Task Delete(
        string bucketKey,
        BucketDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IBucketService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBucketServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBucketServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v3/structured-memory/buckets</c>, but is otherwise the
    /// same as <see cref="IBucketService.Create(BucketCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<MemoryBucket>> Create(
        BucketCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/structured-memory/buckets/{bucketKey}</c>, but is otherwise the
    /// same as <see cref="IBucketService.Retrieve(BucketRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<MemoryBucket>> Retrieve(
        BucketRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BucketRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<MemoryBucket>> Retrieve(
        string bucketKey,
        BucketRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/structured-memory/buckets</c>, but is otherwise the
    /// same as <see cref="IBucketService.List(BucketListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BucketListPage>> List(
        BucketListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v3/structured-memory/buckets/{bucketKey}</c>, but is otherwise the
    /// same as <see cref="IBucketService.Delete(BucketDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Delete(
        BucketDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(BucketDeleteParams, CancellationToken)"/>
    Task<HttpResponse> Delete(
        string bucketKey,
        BucketDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
