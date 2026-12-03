using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Core;

namespace Bem.Models.StructuredMemory.Entries;

/// <summary>
/// A live memory entry. An entry is identified by its bucket, its kind, and its key.
/// Entries are write-once: no request changes a saved entry. To replace one, delete
/// it and create it again.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MemoryEntry, MemoryEntryFromRaw>))]
public sealed record class MemoryEntry : JsonModel
{
    /// <summary>
    /// Unique identifier of the entry (`ment_...`).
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
    /// Attributes of the entry. Object keys come back in storage order, which can
    /// differ from the order they were sent.
    /// </summary>
    public required JsonElement Attributes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotAbsentElement("attributes");
        }
        init { this._rawData.Set("attributes", value); }
    }

    /// <summary>
    /// Key of the bucket that holds the entry.
    /// </summary>
    public required string BucketKey
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("bucketKey");
        }
        init { this._rawData.Set("bucketKey", value); }
    }

    /// <summary>
    /// The date and time the entry was created.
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
    /// Key of the entry: 1 to 256 letters, digits, underscores, hyphens, or periods,
    /// other than `.` and `..`.
    /// </summary>
    public required string Key
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("key");
        }
        init { this._rawData.Set("key", value); }
    }

    /// <summary>
    /// Name of the entry's kind.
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
    /// Number of the kind version whose schema the attributes match.
    /// </summary>
    public required long KindVersionNum
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("kindVersionNum");
        }
        init { this._rawData.Set("kindVersionNum", value); }
    }

    /// <summary>
    /// File of the entry. Omitted when the entry holds no file.
    /// </summary>
    public MemoryEntryFile? File
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<MemoryEntryFile>("file");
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

    /// <summary>
    /// ID of the workflow call whose Write Memory function saved the entry. Omitted
    /// for an entry created through the API.
    /// </summary>
    public string? ProducingCallID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("producingCallID");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("producingCallID", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Attributes;
        _ = this.BucketKey;
        _ = this.CreatedAt;
        _ = this.Key;
        _ = this.KindName;
        _ = this.KindVersionNum;
        this.File?.Validate();
        _ = this.ProducingCallID;
    }

    public MemoryEntry() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MemoryEntry(MemoryEntry memoryEntry)
        : base(memoryEntry) { }
#pragma warning restore CS8618

    public MemoryEntry(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MemoryEntry(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MemoryEntryFromRaw.FromRawUnchecked"/>
    public static MemoryEntry FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MemoryEntryFromRaw : IFromRawJson<MemoryEntry>
{
    /// <inheritdoc/>
    public MemoryEntry FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MemoryEntry.FromRawUnchecked(rawData);
}
