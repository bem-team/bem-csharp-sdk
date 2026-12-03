using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Core;

namespace Bem.Models.StructuredMemory.Buckets;

/// <summary>
/// A bucket holds memory entries under a key you choose, for example one bucket
/// per supplier or per claim. Bucket keys are unique among the live buckets of an environment.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MemoryBucket, MemoryBucketFromRaw>))]
public sealed record class MemoryBucket : JsonModel
{
    /// <summary>
    /// Unique identifier of the bucket (`mbkt_...`).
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
    /// The date and time the bucket was created.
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
    /// Key of the bucket: 1 to 128 letters, digits, underscores, or hyphens. Unique
    /// among the live buckets of the environment.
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
    /// The date and time the bucket was last updated.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updatedAt");
        }
        init { this._rawData.Set("updatedAt", value); }
    }

    /// <summary>
    /// Human-readable name of the bucket. Omitted when the bucket has none.
    /// </summary>
    public string? DisplayName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("displayName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("displayName", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.Key;
        _ = this.UpdatedAt;
        _ = this.DisplayName;
    }

    public MemoryBucket() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MemoryBucket(MemoryBucket memoryBucket)
        : base(memoryBucket) { }
#pragma warning restore CS8618

    public MemoryBucket(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MemoryBucket(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MemoryBucketFromRaw.FromRawUnchecked"/>
    public static MemoryBucket FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MemoryBucketFromRaw : IFromRawJson<MemoryBucket>
{
    /// <inheritdoc/>
    public MemoryBucket FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MemoryBucket.FromRawUnchecked(rawData);
}
