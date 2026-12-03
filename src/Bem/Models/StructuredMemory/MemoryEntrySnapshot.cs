using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Core;

namespace Bem.Models.StructuredMemory;

/// <summary>
/// A memory entry as it was when it was read or saved. A Read Capture and a `write_memory`
/// event carry entries in this shape.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MemoryEntrySnapshot, MemoryEntrySnapshotFromRaw>))]
public sealed record class MemoryEntrySnapshot : JsonModel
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
        _ = this.Key;
        _ = this.KindName;
        _ = this.KindVersionNum;
        this.File?.Validate();
        _ = this.ProducingCallID;
    }

    public MemoryEntrySnapshot() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MemoryEntrySnapshot(MemoryEntrySnapshot memoryEntrySnapshot)
        : base(memoryEntrySnapshot) { }
#pragma warning restore CS8618

    public MemoryEntrySnapshot(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MemoryEntrySnapshot(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MemoryEntrySnapshotFromRaw.FromRawUnchecked"/>
    public static MemoryEntrySnapshot FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MemoryEntrySnapshotFromRaw : IFromRawJson<MemoryEntrySnapshot>
{
    /// <inheritdoc/>
    public MemoryEntrySnapshot FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MemoryEntrySnapshot.FromRawUnchecked(rawData);
}
