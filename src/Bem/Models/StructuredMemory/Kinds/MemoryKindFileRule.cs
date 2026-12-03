using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Core;

namespace Bem.Models.StructuredMemory.Kinds;

/// <summary>
/// The file rule of a kind version. When a version has a file rule, every entry
/// of that version holds exactly one file, of a type that `inputTypes` lists. A
/// rule with no `inputTypes`, an empty `inputTypes`, or any other member returns
/// `400` with `MEMORY_REQUEST_INVALID`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MemoryKindFileRule, MemoryKindFileRuleFromRaw>))]
public sealed record class MemoryKindFileRule : JsonModel
{
    /// <summary>
    /// Entry file types that this version accepts: one or more. `jfif` and `jpg`
    /// are accepted as `jpeg`.
    /// </summary>
    public required IReadOnlyList<ApiEnum<string, MemoryEntryFileType>> InputTypes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<ApiEnum<string, MemoryEntryFileType>>
            >("inputTypes");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ApiEnum<string, MemoryEntryFileType>>>(
                "inputTypes",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.InputTypes)
        {
            item.Validate();
        }
    }

    public MemoryKindFileRule() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MemoryKindFileRule(MemoryKindFileRule memoryKindFileRule)
        : base(memoryKindFileRule) { }
#pragma warning restore CS8618

    public MemoryKindFileRule(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MemoryKindFileRule(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MemoryKindFileRuleFromRaw.FromRawUnchecked"/>
    public static MemoryKindFileRule FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public MemoryKindFileRule(IReadOnlyList<ApiEnum<string, MemoryEntryFileType>> inputTypes)
        : this()
    {
        this.InputTypes = inputTypes;
    }
}

class MemoryKindFileRuleFromRaw : IFromRawJson<MemoryKindFileRule>
{
    /// <inheritdoc/>
    public MemoryKindFileRule FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MemoryKindFileRule.FromRawUnchecked(rawData);
}
