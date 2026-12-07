using System;
using System.Threading;
using System.Threading.Tasks;
using Bem.Core;
using Bem.Models.StructuredMemory.Entries;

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
public interface IEntryService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IEntryServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IEntryService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Create an entry in a bucket. The attributes must match the schema of the kind
    /// version named in the body, and the kind version's file rule decides whether the
    /// entry holds a file.
    ///
    /// <para>Send the body as JSON, with the file base64-encoded in
    /// `file.inputContent`. An entry is write-once: no request changes it after it is
    /// saved.</para>
    /// </summary>
    Task<MemoryEntry> Create(
        EntryCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(EntryCreateParams, CancellationToken)"/>
    Task<MemoryEntry> Create(
        string bucketKey,
        EntryCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a Memory Entry
    /// </summary>
    Task<MemoryEntry> Retrieve(
        EntryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(EntryRetrieveParams, CancellationToken)"/>
    Task<MemoryEntry> Retrieve(
        string entryKey,
        EntryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List Memory Entries
    /// </summary>
    Task<EntryListPage> List(
        EntryListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(EntryListParams, CancellationToken)"/>
    Task<EntryListPage> List(
        string kindName,
        EntryListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete an entry. Its key becomes free for a new entry of the same kind in the
    /// bucket.
    /// </summary>
    Task Delete(EntryDeleteParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Delete(EntryDeleteParams, CancellationToken)"/>
    Task Delete(
        string entryKey,
        EntryDeleteParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IEntryService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IEntryServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IEntryServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v3/structured-memory/buckets/{bucketKey}/entries</c>, but is otherwise the
    /// same as <see cref="IEntryService.Create(EntryCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<MemoryEntry>> Create(
        EntryCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(EntryCreateParams, CancellationToken)"/>
    Task<HttpResponse<MemoryEntry>> Create(
        string bucketKey,
        EntryCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/structured-memory/buckets/{bucketKey}/kinds/{kindName}/entries/{entryKey}</c>, but is otherwise the
    /// same as <see cref="IEntryService.Retrieve(EntryRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<MemoryEntry>> Retrieve(
        EntryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(EntryRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<MemoryEntry>> Retrieve(
        string entryKey,
        EntryRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/structured-memory/buckets/{bucketKey}/kinds/{kindName}/entries</c>, but is otherwise the
    /// same as <see cref="IEntryService.List(EntryListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<EntryListPage>> List(
        EntryListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(EntryListParams, CancellationToken)"/>
    Task<HttpResponse<EntryListPage>> List(
        string kindName,
        EntryListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v3/structured-memory/buckets/{bucketKey}/kinds/{kindName}/entries/{entryKey}</c>, but is otherwise the
    /// same as <see cref="IEntryService.Delete(EntryDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Delete(
        EntryDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(EntryDeleteParams, CancellationToken)"/>
    Task<HttpResponse> Delete(
        string entryKey,
        EntryDeleteParams parameters,
        CancellationToken cancellationToken = default
    );
}
