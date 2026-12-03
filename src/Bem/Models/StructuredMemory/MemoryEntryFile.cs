using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Core;

namespace Bem.Models.StructuredMemory;

/// <summary>
/// The file of a memory entry, as responses return it.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MemoryEntryFile, MemoryEntryFileFromRaw>))]
public sealed record class MemoryEntryFile : JsonModel
{
    /// <summary>
    /// Type of the file.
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
    /// Short-lived link that downloads the file. Each response signs a new link.
    /// Omitted when bem could not sign a link; request the entry again to get one.
    /// </summary>
    public string? DownloadUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("downloadURL");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("downloadURL", value);
        }
    }

    /// <summary>
    /// Name of the file as it was uploaded. Omitted when the upload had no name.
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
        this.InputType.Validate();
        _ = this.DownloadUrl;
        _ = this.Name;
    }

    public MemoryEntryFile() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MemoryEntryFile(MemoryEntryFile memoryEntryFile)
        : base(memoryEntryFile) { }
#pragma warning restore CS8618

    public MemoryEntryFile(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MemoryEntryFile(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MemoryEntryFileFromRaw.FromRawUnchecked"/>
    public static MemoryEntryFile FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public MemoryEntryFile(ApiEnum<string, MemoryEntryFileType> inputType)
        : this()
    {
        this.InputType = inputType;
    }
}

class MemoryEntryFileFromRaw : IFromRawJson<MemoryEntryFile>
{
    /// <inheritdoc/>
    public MemoryEntryFile FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MemoryEntryFile.FromRawUnchecked(rawData);
}
