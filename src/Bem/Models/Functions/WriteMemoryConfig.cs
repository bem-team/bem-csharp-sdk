using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Core;

namespace Bem.Models.Functions;

/// <summary>
/// The kind and kind version that a Write Memory function saves entries under. The
/// kind version must have no file rule, because a Write Memory function saves no
/// file; a kind version with a file rule returns `400` with `MEMORY_KIND_REQUIRES_FILE`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<WriteMemoryConfig, WriteMemoryConfigFromRaw>))]
public sealed record class WriteMemoryConfig : JsonModel
{
    /// <summary>
    /// Name of the kind. An unknown kind returns `400` with `MEMORY_KIND_NOT_FOUND`.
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
    /// Number of the kind version, 1 or greater. An unknown version returns `400`
    /// with `MEMORY_KIND_VERSION_NOT_FOUND`.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.KindName;
        _ = this.KindVersionNum;
    }

    public WriteMemoryConfig() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public WriteMemoryConfig(WriteMemoryConfig writeMemoryConfig)
        : base(writeMemoryConfig) { }
#pragma warning restore CS8618

    public WriteMemoryConfig(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    WriteMemoryConfig(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="WriteMemoryConfigFromRaw.FromRawUnchecked"/>
    public static WriteMemoryConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class WriteMemoryConfigFromRaw : IFromRawJson<WriteMemoryConfig>
{
    /// <inheritdoc/>
    public WriteMemoryConfig FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        WriteMemoryConfig.FromRawUnchecked(rawData);
}
