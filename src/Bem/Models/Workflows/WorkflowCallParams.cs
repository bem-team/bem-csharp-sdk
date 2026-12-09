using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Core;
using Bem.Models.Eval.Score;
using Outputs = Bem.Models.Outputs;

namespace Bem.Models.Workflows;

/// <summary>
/// **Invoke a workflow.**
///
/// <para>Submit the input file as either a multipart form request or a JSON request
/// with base64-encoded file content. The workflow name is derived from the URL path.</para>
///
/// <para>## Input Formats</para>
///
/// <para>- **Multipart form** (`multipart/form-data`): attach the file directly
/// via the `file` or `files` fields. Set `wait` in the form body to control synchronous
/// behaviour. For `files`, an optional `tags` field labels each file, aligned positionally
/// by index. - **JSON** (`application/json`): base64-encode the file content and
/// set it in `input.singleFile.inputContent` or `input.batchFiles.inputs[*].inputContent`.
/// Pass `wait=true` as a query parameter to control synchronous behaviour.</para>
///
/// <para>## Synchronous vs Asynchronous</para>
///
/// <para>By default the call is created asynchronously and this endpoint returns
/// `202 Accepted` immediately with a `pending` call object. Set `wait` to `true`
/// to block until the call completes (up to 30 seconds):</para>
///
/// <para>- On success: returns `200 OK` with the completed call, `outputs` populated
/// - On failure: returns `500 Internal Server Error` with the call and an `error`
/// message - On timeout: returns `202 Accepted` with the still-running call</para>
///
/// <para>## Tracking</para>
///
/// <para>Poll `GET /v3/calls/{callID}` to check status, or configure a webhook subscription
/// to receive events when the call finishes.</para>
///
/// <para>## CLI Usage</para>
///
/// <para>Use `@path/to/file` inside JSON string values to embed file contents automatically.
/// Binary files (PDF, images, audio) are base64-encoded; text files are embedded
/// as strings.</para>
///
/// <para>Single file (synchronous): ```bash bem workflows call \   --workflow-name
/// my-workflow \   --input.single-file '{"inputContent": "@invoice.pdf", "inputType":
/// "pdf"}' \   --wait ```</para>
///
/// <para>Single file (asynchronous, returns callID immediately): ```bash bem workflows
/// call \   --workflow-name my-workflow \   --input.single-file '{"inputContent":
/// "@invoice.pdf", "inputType": "pdf"}' ```</para>
///
/// <para>Batch files: ```bash bem workflows call \   --workflow-name my-workflow
/// \   --input.batch-files '{"inputs": [{"inputContent": "@a.pdf", "inputType": "pdf"},
/// {"inputContent": "@b.png", "inputType": "png"}]}' ```</para>
///
/// <para>Alternative: pass the full `--input` flag as JSON: ```bash bem workflows
/// call \   --workflow-name my-workflow \   --input '{"singleFile": {"inputContent":
/// "@invoice.pdf", "inputType": "pdf"}}' \   --wait ```</para>
///
/// <para>**Important:** `--wait` is a boolean flag. Use `--wait` or `--wait=true`.
/// Do **not** use `--wait true` (with a space) — the `true` will be parsed as an
/// unexpected positional argument.</para>
///
/// <para>Supported `inputType` values: csv, docx, email, heic, heif, html, jfif,
/// jpeg, json, m4a, mp3, mov, mp4, pdf, png, pptx, text, wav, webp, xls, xlsx, xml.
/// `jfif` (and `jpg`) are normalized to `jpeg`.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class WorkflowCallParams : ParamsBase
{
    readonly MultipartJsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, MultipartJsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? WorkflowName { get; init; }

    /// <summary>
    /// Input file(s) for a call. Provide exactly one of `singleFile` or `batchFiles`.
    ///
    /// <para>In the CLI, use the nested flags `--input.single-file` or `--input.batch-files`
    /// with `@path/to/file` for automatic file embedding: `--input.single-file '{"inputContent":
    /// "@invoice.pdf", "inputType": "pdf"}' --wait`</para>
    /// </summary>
    public required Input Input
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<Input>("input");
        }
        init { this._rawBodyData.Set("input", value); }
    }

    /// <summary>
    /// Block until the call completes (up to 30 seconds) and return the finished
    /// call object. Default: `false`. This is a boolean flag — use `--wait` or `--wait=true`,
    /// not `--wait true`.
    /// </summary>
    public bool? Wait
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<bool>("wait");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("wait", value);
        }
    }

    /// <summary>
    /// Optional bucket NAME that entities extracted by the workflow's parse function(s)
    /// land in. Resolution precedence: this call-level bucket &gt; the parse function's
    /// configured `defaultBucket` &gt; the account+environment default bucket. A
    /// non-existent bucket name returns 400, but only when the workflow contains
    /// a parse function; on a parse-free workflow it is ignored.
    /// </summary>
    public string? Bucket
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("bucket");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("bucket", value);
        }
    }

    /// <summary>
    /// Your reference ID for tracking this call.
    /// </summary>
    public string? CallReferenceID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("callReferenceID");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("callReferenceID", value);
        }
    }

    /// <summary>
    /// Structured Memory input: the selectors the workflow's Read Memory node reads
    /// (`read`) and the entry its Write Memory node saves (`write`). Required when
    /// the workflow has either node, and refused when it has neither.
    /// </summary>
    public global::Bem.Models.Workflows.Memory? Memory
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<global::Bem.Models.Workflows.Memory>(
                "memory"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("memory", value);
        }
    }

    /// <summary>
    /// Arbitrary JSON object attached to this call. Stored on the call record and
    /// injected into `transformedContent` under the reserved `_metadata` key (alongside
    /// `referenceID`). Must be a JSON object. Maximum size: 4 KB.
    /// </summary>
    public JsonElement? Metadata
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<JsonElement>("metadata");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("metadata", value);
        }
    }

    public WorkflowCallParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public WorkflowCallParams(WorkflowCallParams workflowCallParams)
        : base(workflowCallParams)
    {
        this.WorkflowName = workflowCallParams.WorkflowName;

        this._rawBodyData = new(workflowCallParams._rawBodyData);
    }
#pragma warning restore CS8618

    public WorkflowCallParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, MultipartJsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    WorkflowCallParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, MultipartJsonElement> rawBodyData,
        string workflowName
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.WorkflowName = workflowName;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static WorkflowCallParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, MultipartJsonElement> rawBodyData,
        string workflowName
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            workflowName
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, MultipartJsonElement>()
                {
                    ["WorkflowName"] = JsonSerializer.SerializeToElement(this.WorkflowName),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(WorkflowCallParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.WorkflowName?.Equals(other.WorkflowName) ?? other.WorkflowName == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/v3/workflows/{0}/call", this.WorkflowName)
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override HttpContent? BodyContent()
    {
        // The server also accepts a multipart/form-data body (`file`/`files` fields),
        // but this generated model only ever carries JSON-compatible values (Input,
        // Bucket, CallReferenceID, Metadata) with file bytes pre-encoded as base64
        // strings — never raw BinaryContent. Serializing it as multipart anyway sends
        // no `input` field the server recognizes, so calls fail with "no files
        // provided". Prefer JSON, matching what every other SDK sends. Fall back to
        // multipart only if a caller has actually attached raw binary content.
        var rawBodyData = this.RawBodyData;
        if (rawBodyData.Values.Any(element => element.BinaryContents.Count > 0))
        {
            return MultipartJsonSerializer.Serialize(rawBodyData);
        }

        var jsonBody = new Dictionary<string, JsonElement>();
        foreach (var item in rawBodyData)
        {
            jsonBody[item.Key] = item.Value.Json;
        }

        return new StringContent(
            JsonSerializer.Serialize(jsonBody, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        );
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// Input file(s) for a call. Provide exactly one of `singleFile` or `batchFiles`.
///
/// <para>In the CLI, use the nested flags `--input.single-file` or `--input.batch-files`
/// with `@path/to/file` for automatic file embedding: `--input.single-file '{"inputContent":
/// "@invoice.pdf", "inputType": "pdf"}' --wait`</para>
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Input, InputFromRaw>))]
public sealed record class Input : JsonModel
{
    /// <summary>
    /// Multiple files to process in one call. Each item in the `inputs` array has
    /// its own `inputContent` and `inputType`.
    /// </summary>
    public BatchFiles? BatchFiles
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BatchFiles>("batchFiles");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("batchFiles", value);
        }
    }

    /// <summary>
    /// A single file input with base64-encoded content.
    ///
    /// <para>When using the Bem CLI, use `@path/to/file` in the `inputContent` field
    /// to automatically read and base64-encode the file: `--input.single-file '{"inputContent":
    /// "@file.pdf", "inputType": "pdf"}' --wait`</para>
    /// </summary>
    public FileInput? SingleFile
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FileInput>("singleFile");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("singleFile", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.BatchFiles?.Validate();
        this.SingleFile?.Validate();
    }

    public Input() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Input(Input input)
        : base(input) { }
#pragma warning restore CS8618

    public Input(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Input(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InputFromRaw.FromRawUnchecked"/>
    public static Input FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InputFromRaw : IFromRawJson<Input>
{
    /// <inheritdoc/>
    public Input FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Input.FromRawUnchecked(rawData);
}

/// <summary>
/// Multiple files to process in one call. Each item in the `inputs` array has its
/// own `inputContent` and `inputType`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BatchFiles, BatchFilesFromRaw>))]
public sealed record class BatchFiles : JsonModel
{
    public IReadOnlyList<BatchFilesInput>? Inputs
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<BatchFilesInput>>("inputs");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<BatchFilesInput>?>(
                "inputs",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Inputs ?? [])
        {
            item.Validate();
        }
    }

    public BatchFiles() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BatchFiles(BatchFiles batchFiles)
        : base(batchFiles) { }
#pragma warning restore CS8618

    public BatchFiles(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BatchFiles(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BatchFilesFromRaw.FromRawUnchecked"/>
    public static BatchFiles FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BatchFilesFromRaw : IFromRawJson<BatchFiles>
{
    /// <inheritdoc/>
    public BatchFiles FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BatchFiles.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<BatchFilesInput, BatchFilesInputFromRaw>))]
public sealed record class BatchFilesInput : JsonModel
{
    /// <summary>
    /// Base64-encoded file content. In the Bem CLI, use `@path/to/file` to embed
    /// file contents automatically.
    /// </summary>
    public required string InputContent
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("inputContent");
        }
        init { this._rawData.Set("inputContent", value); }
    }

    /// <summary>
    /// The input type of the content you're sending for transformation.
    ///
    /// <para>`jfif` is accepted as an alias for `jpeg` — JFIF is the same format
    /// under a different extension — and is normalized to `jpeg`, so responses and
    /// webhooks report `jpeg` for a JFIF upload. The undeclared alias `jpg` behaves
    /// the same way.</para>
    /// </summary>
    public required ApiEnum<string, Outputs::InputType> InputType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Outputs::InputType>>("inputType");
        }
        init { this._rawData.Set("inputType", value); }
    }

    public string? ItemReferenceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("itemReferenceID");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("itemReferenceID", value);
        }
    }

    /// <summary>
    /// Caller-supplied label for this document (e.g. "invoice", "purchase_order"),
    /// shown to the model to help it tell inputs apart. Currently used by Join functions.
    /// </summary>
    public string? Tag
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("tag");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("tag", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.InputContent;
        this.InputType.Validate();
        _ = this.ItemReferenceID;
        _ = this.Tag;
    }

    public BatchFilesInput() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BatchFilesInput(BatchFilesInput batchFilesInput)
        : base(batchFilesInput) { }
#pragma warning restore CS8618

    public BatchFilesInput(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BatchFilesInput(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BatchFilesInputFromRaw.FromRawUnchecked"/>
    public static BatchFilesInput FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BatchFilesInputFromRaw : IFromRawJson<BatchFilesInput>
{
    /// <inheritdoc/>
    public BatchFilesInput FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BatchFilesInput.FromRawUnchecked(rawData);
}

/// <summary>
/// Structured Memory input: the selectors the workflow's Read Memory node reads (`read`)
/// and the entry its Write Memory node saves (`write`). Required when the workflow
/// has either node, and refused when it has neither.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<global::Bem.Models.Workflows.Memory, MemoryFromRaw>))]
public sealed record class Memory : JsonModel
{
    /// <summary>
    /// 1 to 10 selectors. Together they must resolve to at most 20 entries, and
    /// the files of those entries must total at most 100 MB, or the call returns
    /// `400` with `MEMORY_READ_LIMIT_EXCEEDED`. Every bucket and kind they name
    /// must exist.
    ///
    /// <para>A call with a Read Memory node refuses video and `xlsx` input. When
    /// a selected entry holds a file, the call input must be one PDF or one image.</para>
    /// </summary>
    public IReadOnlyList<string>? Read
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("read");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "read",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The one entry the call's Write Memory node saves. The bucket must exist when
    /// the call is made. The save fails if a live entry of the function's kind already
    /// has the key in the bucket.
    /// </summary>
    public string? Write
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("write");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("write", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Read;
        _ = this.Write;
    }

    public Memory() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Memory(global::Bem.Models.Workflows.Memory memory)
        : base(memory) { }
#pragma warning restore CS8618

    public Memory(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Memory(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MemoryFromRaw.FromRawUnchecked"/>
    public static global::Bem.Models.Workflows.Memory FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MemoryFromRaw : IFromRawJson<global::Bem.Models.Workflows.Memory>
{
    /// <inheritdoc/>
    public global::Bem.Models.Workflows.Memory FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => global::Bem.Models.Workflows.Memory.FromRawUnchecked(rawData);
}
