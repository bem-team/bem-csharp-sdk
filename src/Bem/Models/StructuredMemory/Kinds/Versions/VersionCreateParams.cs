using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Bem.Core;

namespace Bem.Models.StructuredMemory.Kinds.Versions;

/// <summary>
/// Create the next version of a kind. The new version's number is the kind's `latestVersionNum`
/// plus one. Existing entries keep the version they were saved under.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class VersionCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? KindName { get; init; }

    /// <summary>
    /// JSON Schema that the `attributes` of every entry of the new version must match.
    /// The root must be an object, and the schema follows the same rules as an Extract
    /// function's `outputSchema`. A schema that breaks these rules returns `400`
    /// with `MEMORY_REQUEST_INVALID`, and `error` names `attributesSchema`.
    /// </summary>
    public required JsonElement AttributesSchema
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotAbsentElement("attributesSchema");
        }
        init { this._rawBodyData.Set("attributesSchema", value); }
    }

    /// <summary>
    /// File rule of the new version. Omit it when entries of this version hold no
    /// file. Set it, with the accepted types in `inputTypes`, when every entry of
    /// this version must hold one file.
    /// </summary>
    public MemoryKindFileRule? File
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<MemoryKindFileRule>("file");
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

    public VersionCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VersionCreateParams(VersionCreateParams versionCreateParams)
        : base(versionCreateParams)
    {
        this.KindName = versionCreateParams.KindName;

        this._rawBodyData = new(versionCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public VersionCreateParams(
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
    VersionCreateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string kindName
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.KindName = kindName;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static VersionCreateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string kindName
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            kindName
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["KindName"] = JsonSerializer.SerializeToElement(this.KindName),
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

    public virtual bool Equals(VersionCreateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.KindName?.Equals(other.KindName) ?? other.KindName == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/v3/structured-memory/kinds/{0}/versions", this.KindName)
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
