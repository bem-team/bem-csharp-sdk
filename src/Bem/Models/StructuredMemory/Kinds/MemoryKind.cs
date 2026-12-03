using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Core;

namespace Bem.Models.StructuredMemory.Kinds;

/// <summary>
/// A kind is a named category of memory entry, such as `supplier-profile` or `invoice`.
/// Each kind has numbered versions; a version fixes the attributes schema and the
/// file rule of the entries saved under it. Kind names are unique in an environment.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MemoryKind, MemoryKindFromRaw>))]
public sealed record class MemoryKind : JsonModel
{
    /// <summary>
    /// Unique identifier of the kind (`mknd_...`).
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
    /// The date and time the kind was created.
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
    /// Number of the newest version of the kind. Version numbers start at 1.
    /// </summary>
    public required long LatestVersionNum
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("latestVersionNum");
        }
        init { this._rawData.Set("latestVersionNum", value); }
    }

    /// <summary>
    /// Name of the kind: 1 to 128 letters, digits, underscores, or hyphens. Unique
    /// in the environment.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// The date and time the kind was last updated.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.LatestVersionNum;
        _ = this.Name;
        _ = this.UpdatedAt;
    }

    public MemoryKind() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MemoryKind(MemoryKind memoryKind)
        : base(memoryKind) { }
#pragma warning restore CS8618

    public MemoryKind(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MemoryKind(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MemoryKindFromRaw.FromRawUnchecked"/>
    public static MemoryKind FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MemoryKindFromRaw : IFromRawJson<MemoryKind>
{
    /// <inheritdoc/>
    public MemoryKind FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MemoryKind.FromRawUnchecked(rawData);
}
