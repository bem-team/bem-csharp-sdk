using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Core;
using Bem.Models.StructuredMemory;

namespace Bem.Models.Calls;

/// <summary>
/// What a workflow call read from memory: its selectors and the entries they resolved
/// to when bem accepted the call. Present only on calls of a workflow with a Read
/// Memory node.
///
/// <para>The Extract that the Read Memory node feeds receives these entries as context.
/// An evaluation of that Extract's output runs without the Read Capture.</para>
/// </summary>
[JsonConverter(typeof(JsonModelConverter<CallReadCapture, CallReadCaptureFromRaw>))]
public sealed record class CallReadCapture : JsonModel
{
    /// <summary>
    /// The entries the selectors resolved to: at most 20.
    /// </summary>
    public required IReadOnlyList<MemoryEntrySnapshot> Entries
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<MemoryEntrySnapshot>>("entries");
        }
        init
        {
            this._rawData.Set<ImmutableArray<MemoryEntrySnapshot>>(
                "entries",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The call's selectors in normalized form, for example `bem://memory/buckets/supplier-1042?kind=invoice`.
    /// They can differ in form from the strings the call sent.
    /// </summary>
    public required IReadOnlyList<string> Selectors
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("selectors");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "selectors",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Entries)
        {
            item.Validate();
        }
        _ = this.Selectors;
    }

    public CallReadCapture() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CallReadCapture(CallReadCapture callReadCapture)
        : base(callReadCapture) { }
#pragma warning restore CS8618

    public CallReadCapture(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CallReadCapture(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CallReadCaptureFromRaw.FromRawUnchecked"/>
    public static CallReadCapture FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CallReadCaptureFromRaw : IFromRawJson<CallReadCapture>
{
    /// <inheritdoc/>
    public CallReadCapture FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CallReadCapture.FromRawUnchecked(rawData);
}
