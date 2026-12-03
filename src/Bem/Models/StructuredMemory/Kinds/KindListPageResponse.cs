using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Core;

namespace Bem.Models.StructuredMemory.Kinds;

/// <summary>
/// One page of kinds, ordered by kind name.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<KindListPageResponse, KindListPageResponseFromRaw>))]
public sealed record class KindListPageResponse : JsonModel
{
    public required IReadOnlyList<MemoryKind> Kinds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<MemoryKind>>("kinds");
        }
        init
        {
            this._rawData.Set<ImmutableArray<MemoryKind>>(
                "kinds",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Number of kinds in the environment, ignoring pagination.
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
        foreach (var item in this.Kinds)
        {
            item.Validate();
        }
        _ = this.TotalCount;
    }

    public KindListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public KindListPageResponse(KindListPageResponse kindListPageResponse)
        : base(kindListPageResponse) { }
#pragma warning restore CS8618

    public KindListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    KindListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="KindListPageResponseFromRaw.FromRawUnchecked"/>
    public static KindListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class KindListPageResponseFromRaw : IFromRawJson<KindListPageResponse>
{
    /// <inheritdoc/>
    public KindListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => KindListPageResponse.FromRawUnchecked(rawData);
}
