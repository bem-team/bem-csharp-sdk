using System;
using System.Threading;
using System.Threading.Tasks;
using Bem.Core;
using Bem.Models.StructuredMemory.Kinds;
using Bem.Services.StructuredMemory.Kinds;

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
public interface IKindService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IKindServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IKindService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IVersionService Versions { get; }

    /// <summary>
    /// Create a kind and its version 1.
    /// </summary>
    Task<MemoryKind> Create(
        KindCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List Memory Kinds
    /// </summary>
    Task<KindListPage> List(
        KindListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IKindService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IKindServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IKindServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IVersionServiceWithRawResponse Versions { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v3/structured-memory/kinds</c>, but is otherwise the
    /// same as <see cref="IKindService.Create(KindCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<MemoryKind>> Create(
        KindCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/structured-memory/kinds</c>, but is otherwise the
    /// same as <see cref="IKindService.List(KindListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<KindListPage>> List(
        KindListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
