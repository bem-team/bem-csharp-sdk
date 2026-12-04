using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Core;

namespace Bem.Models.StructuredMemory.Entries;

/// <summary>
/// Create an entry in a bucket. The attributes must match the schema of the kind
/// version named in the body, and the kind version's file rule decides whether the
/// entry holds a file.
///
/// <para>Send the body as JSON, with the file base64-encoded in `file.inputContent`.
/// An entry is write-once: no request changes it after it is saved.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class EntryCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? BucketKey { get; init; }

    /// <summary>
    /// Attributes of the entry. They must match the kind version's `attributesSchema`,
    /// or the request returns `400` with `MEMORY_ATTRIBUTES_INVALID`.
    /// </summary>
    public required JsonElement Attributes
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotAbsentElement("attributes");
        }
        init { this._rawBodyData.Set("attributes", value); }
    }

    /// <summary>
    /// Key of the entry: 1 to 256 letters, digits, underscores, hyphens, or periods,
    /// other than `.` and `..`. A live entry of the same kind with the same key in
    /// the bucket returns `409` with `MEMORY_IDENTITY_OCCUPIED`.
    /// </summary>
    public required string Key
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("key");
        }
        init { this._rawBodyData.Set("key", value); }
    }

    /// <summary>
    /// Name of the entry's kind. An unknown kind returns `400` with `MEMORY_KIND_NOT_FOUND`.
    /// </summary>
    public required string KindName
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("kindName");
        }
        init { this._rawBodyData.Set("kindName", value); }
    }

    /// <summary>
    /// Number of the kind version the attributes must match. An unknown version
    /// returns `400` with `MEMORY_KIND_VERSION_NOT_FOUND`.
    /// </summary>
    public required long KindVersionNum
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullStruct<long>("kindVersionNum");
        }
        init { this._rawBodyData.Set("kindVersionNum", value); }
    }

    /// <summary>
    /// File of the entry. Required when the kind version has a file rule, and refused
    /// when it has none; either mistake returns `400` with `MEMORY_FILE_INVALID`.
    /// </summary>
    public File? File
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<File>("file");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("file", value);
        }
    }

    public EntryCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public EntryCreateParams(EntryCreateParams entryCreateParams)
        : base(entryCreateParams)
    {
        this.BucketKey = entryCreateParams.BucketKey;

        this._rawBodyData = new(entryCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public EntryCreateParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    EntryCreateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string bucketKey
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.BucketKey = bucketKey;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static EntryCreateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string bucketKey
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            bucketKey
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["BucketKey"] = JsonSerializer.SerializeToElement(this.BucketKey),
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

    public virtual bool Equals(EntryCreateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.BucketKey?.Equals(other.BucketKey) ?? other.BucketKey == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/v3/structured-memory/buckets/{0}/entries", this.BucketKey)
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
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
/// File of the entry. Required when the kind version has a file rule, and refused
/// when it has none; either mistake returns `400` with `MEMORY_FILE_INVALID`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<File, FileFromRaw>))]
public sealed record class File : JsonModel
{
    /// <summary>
    /// Base64-encoded file content, at most 50 MB once decoded. The bytes must be
    /// a file of `inputType`. In the Bem CLI, use `@path/to/file` to embed the file automatically.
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
    /// Type of the file. The kind version's file rule must accept it. `jfif` and
    /// `jpg` are accepted as `jpeg`.
    /// </summary>
    public required ApiEnum<string, MemoryEntryFileType> InputType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, MemoryEntryFileType>>("inputType");
        }
        init { this._rawData.Set("inputType", value); }
    }

    /// <summary>
    /// Name of the file, used when the file is downloaded. At most 255 bytes, with
    /// no control characters.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("name", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.InputContent;
        this.InputType.Validate();
        _ = this.Name;
    }

    public File() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public File(File file)
        : base(file) { }
#pragma warning restore CS8618

    public File(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    File(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="FileFromRaw.FromRawUnchecked"/>
    public static File FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class FileFromRaw : IFromRawJson<File>
{
    /// <inheritdoc/>
    public File FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        File.FromRawUnchecked(rawData);
}
