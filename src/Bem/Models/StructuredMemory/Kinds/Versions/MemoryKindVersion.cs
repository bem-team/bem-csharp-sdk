using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Core;

namespace Bem.Models.StructuredMemory.Kinds.Versions;

/// <summary>
/// One version of a kind. A version never changes after it is created: to change
/// a kind's schema or file rule, create a new version.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MemoryKindVersion, MemoryKindVersionFromRaw>))]
public sealed record class MemoryKindVersion : JsonModel
{
    /// <summary>
    /// Unique identifier of the kind version (`mkndv_...`).
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// JSON Schema that the `attributes` of every entry of this version match. Object
    /// keys come back in storage order, which can differ from the order they were sent.
    /// </summary>
    public required JsonElement AttributesSchema
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotAbsentElement("attributesSchema");
        }
        init { this._rawData.Set("attributesSchema", value); }
    }

    /// <summary>
    /// The date and time the version was created.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("createdAt");
        }
        init { this._rawData.Set("createdAt", value); }
    }

    /// <summary>
    /// Name of the kind this version belongs to.
    /// </summary>
    public required string KindName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("kindName");
        }
        init { this._rawData.Set("kindName", value); }
    }

    /// <summary>
    /// Number of this version within its kind. Starts at 1.
    /// </summary>
    public required long VersionNum
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("versionNum");
        }
        init { this._rawData.Set("versionNum", value); }
    }

    /// <summary>
    /// File rule of this version. Omitted when entries of this version hold no file.
    /// </summary>
    public MemoryKindFileRule? File
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<MemoryKindFileRule>("file");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("file", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.AttributesSchema;
        _ = this.CreatedAt;
        _ = this.KindName;
        _ = this.VersionNum;
        this.File?.Validate();
    }

    public MemoryKindVersion() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MemoryKindVersion(MemoryKindVersion memoryKindVersion)
        : base(memoryKindVersion) { }
#pragma warning restore CS8618

    public MemoryKindVersion(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MemoryKindVersion(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MemoryKindVersionFromRaw.FromRawUnchecked"/>
    public static MemoryKindVersion FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MemoryKindVersionFromRaw : IFromRawJson<MemoryKindVersion>
{
    /// <inheritdoc/>
    public MemoryKindVersion FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MemoryKindVersion.FromRawUnchecked(rawData);
}
