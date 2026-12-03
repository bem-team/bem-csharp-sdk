using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Core;

namespace Bem.Models.StructuredMemory.Entries;

/// <summary>
/// One page of entries of one kind in one bucket, ordered by entry key.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<EntryListPageResponse, EntryListPageResponseFromRaw>))]
public sealed record class EntryListPageResponse : JsonModel
{
    public required IReadOnlyList<MemoryEntry> Entries
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<MemoryEntry>>("entries");
        }
        init
        {
            this._rawData.Set<ImmutableArray<MemoryEntry>>(
                "entries",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Number of live entries of the kind in the bucket, ignoring pagination.
    /// </summary>
    public required long TotalCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("totalCount");
        }
        init { this._rawData.Set("totalCount", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Entries)
        {
            item.Validate();
        }
        _ = this.TotalCount;
    }

    public EntryListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public EntryListPageResponse(EntryListPageResponse entryListPageResponse)
        : base(entryListPageResponse) { }
#pragma warning restore CS8618

    public EntryListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    EntryListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="EntryListPageResponseFromRaw.FromRawUnchecked"/>
    public static EntryListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class EntryListPageResponseFromRaw : IFromRawJson<EntryListPageResponse>
{
    /// <inheritdoc/>
    public EntryListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => EntryListPageResponse.FromRawUnchecked(rawData);
}
