using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Core;
using Bem.Exceptions;

namespace Bem.Models.Functions;

/// <summary>
/// V3 create/update variants of the shared function payloads.
///
/// <para>The V3 Functions API no longer accepts the legacy `transform` or `analyze`
/// function types when creating new functions or updating existing ones — both have
/// been unified under `extract`. Existing functions of those types remain readable
/// and callable via V3, so the V3 read-side unions still include `transform` and
/// `analyze` variants.</para>
///
/// <para>The V3 API also exposes `classify` in place of the legacy `route` type on
/// create/update, with `classifications` in place of `routes`. Read-side `ClassifyFunction`
/// / `ClassifyFunctionVersion` / `ClassificationList` are defined in the shared
/// functions models and used by both the V2 and V3 response unions (existing classify
/// functions are returned from V2 GET endpoints verbatim).V3 wire form of the classify
/// function upsert payload.</para>
/// </summary>
[JsonConverter(typeof(UpdateFunctionConverter))]
public record class UpdateFunction : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public JsonElement Type
    {
        get
        {
            return Match(
                extract: (x) => x.Type,
                classify: (x) => x.Type,
                send: (x) => x.Type,
                split: (x) => x.Type,
                join: (x) => x.Type,
                payloadShaping: (x) => x.Type,
                enrich: (x) => x.Type,
                parse: (x) => x.Type,
                render: (x) => x.Type,
                evaluation: (x) => x.Type,
                readMemory: (x) => x.Type,
                writeMemory: (x) => x.Type
            );
        }
    }

    public string? DisplayName
    {
        get
        {
            return Match<string?>(
                extract: (x) => x.DisplayName,
                classify: (x) => x.DisplayName,
                send: (x) => x.DisplayName,
                split: (x) => x.DisplayName,
                join: (x) => x.DisplayName,
                payloadShaping: (x) => x.DisplayName,
                enrich: (_) => null,
                parse: (x) => x.DisplayName,
                render: (x) => x.DisplayName,
                evaluation: (x) => x.DisplayName,
                readMemory: (x) => x.DisplayName,
                writeMemory: (x) => x.DisplayName
            );
        }
    }

    public string? FunctionName
    {
        get
        {
            return Match<string?>(
                extract: (x) => x.FunctionName,
                classify: (x) => x.FunctionName,
                send: (x) => x.FunctionName,
                split: (x) => x.FunctionName,
                join: (x) => x.FunctionName,
                payloadShaping: (x) => x.FunctionName,
                enrich: (_) => null,
                parse: (x) => x.FunctionName,
                render: (x) => x.FunctionName,
                evaluation: (x) => x.FunctionName,
                readMemory: (x) => x.FunctionName,
                writeMemory: (x) => x.FunctionName
            );
        }
    }

    public JsonElement? OutputSchema
    {
        get
        {
            return Match<JsonElement?>(
                extract: (x) => x.OutputSchema,
                classify: (_) => null,
                send: (_) => null,
                split: (_) => null,
                join: (x) => x.OutputSchema,
                payloadShaping: (_) => null,
                enrich: (_) => null,
                parse: (_) => null,
                render: (_) => null,
                evaluation: (_) => null,
                readMemory: (_) => null,
                writeMemory: (_) => null
            );
        }
    }

    public string? OutputSchemaName
    {
        get
        {
            return Match<string?>(
                extract: (x) => x.OutputSchemaName,
                classify: (_) => null,
                send: (_) => null,
                split: (_) => null,
                join: (x) => x.OutputSchemaName,
                payloadShaping: (_) => null,
                enrich: (_) => null,
                parse: (_) => null,
                render: (_) => null,
                evaluation: (_) => null,
                readMemory: (_) => null,
                writeMemory: (_) => null
            );
        }
    }

    public string? Description
    {
        get
        {
            return Match<string?>(
                extract: (_) => null,
                classify: (x) => x.Description,
                send: (_) => null,
                split: (_) => null,
                join: (x) => x.Description,
                payloadShaping: (_) => null,
                enrich: (_) => null,
                parse: (_) => null,
                render: (_) => null,
                evaluation: (_) => null,
                readMemory: (_) => null,
                writeMemory: (_) => null
            );
        }
    }

    public UpdateFunction(UpdateFunctionExtract value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpdateFunction(UpdateFunctionClassify value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpdateFunction(UpdateFunctionSend value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpdateFunction(UpdateFunctionSplit value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpdateFunction(UpdateFunctionJoin value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpdateFunction(UpdateFunctionPayloadShaping value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpdateFunction(UpdateFunctionEnrich value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpdateFunction(UpdateFunctionParse value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpdateFunction(UpdateFunctionRender value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpdateFunction(UpdateFunctionEvaluation value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpdateFunction(UpdateFunctionReadMemory value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpdateFunction(UpdateFunctionWriteMemory value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpdateFunction(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UpdateFunctionExtract"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickExtract(out var value)) {
    ///     // `value` is of type `UpdateFunctionExtract`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickExtract([NotNullWhen(true)] out UpdateFunctionExtract? value)
    {
        value = this.Value as UpdateFunctionExtract;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UpdateFunctionClassify"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickClassify(out var value)) {
    ///     // `value` is of type `UpdateFunctionClassify`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickClassify([NotNullWhen(true)] out UpdateFunctionClassify? value)
    {
        value = this.Value as UpdateFunctionClassify;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UpdateFunctionSend"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSend(out var value)) {
    ///     // `value` is of type `UpdateFunctionSend`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSend([NotNullWhen(true)] out UpdateFunctionSend? value)
    {
        value = this.Value as UpdateFunctionSend;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UpdateFunctionSplit"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSplit(out var value)) {
    ///     // `value` is of type `UpdateFunctionSplit`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSplit([NotNullWhen(true)] out UpdateFunctionSplit? value)
    {
        value = this.Value as UpdateFunctionSplit;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UpdateFunctionJoin"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickJoin(out var value)) {
    ///     // `value` is of type `UpdateFunctionJoin`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickJoin([NotNullWhen(true)] out UpdateFunctionJoin? value)
    {
        value = this.Value as UpdateFunctionJoin;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UpdateFunctionPayloadShaping"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPayloadShaping(out var value)) {
    ///     // `value` is of type `UpdateFunctionPayloadShaping`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPayloadShaping([NotNullWhen(true)] out UpdateFunctionPayloadShaping? value)
    {
        value = this.Value as UpdateFunctionPayloadShaping;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UpdateFunctionEnrich"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEnrich(out var value)) {
    ///     // `value` is of type `UpdateFunctionEnrich`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEnrich([NotNullWhen(true)] out UpdateFunctionEnrich? value)
    {
        value = this.Value as UpdateFunctionEnrich;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UpdateFunctionParse"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickParse(out var value)) {
    ///     // `value` is of type `UpdateFunctionParse`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickParse([NotNullWhen(true)] out UpdateFunctionParse? value)
    {
        value = this.Value as UpdateFunctionParse;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UpdateFunctionRender"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRender(out var value)) {
    ///     // `value` is of type `UpdateFunctionRender`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRender([NotNullWhen(true)] out UpdateFunctionRender? value)
    {
        value = this.Value as UpdateFunctionRender;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UpdateFunctionEvaluation"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEvaluation(out var value)) {
    ///     // `value` is of type `UpdateFunctionEvaluation`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEvaluation([NotNullWhen(true)] out UpdateFunctionEvaluation? value)
    {
        value = this.Value as UpdateFunctionEvaluation;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UpdateFunctionReadMemory"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickReadMemory(out var value)) {
    ///     // `value` is of type `UpdateFunctionReadMemory`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickReadMemory([NotNullWhen(true)] out UpdateFunctionReadMemory? value)
    {
        value = this.Value as UpdateFunctionReadMemory;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UpdateFunctionWriteMemory"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickWriteMemory(out var value)) {
    ///     // `value` is of type `UpdateFunctionWriteMemory`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickWriteMemory([NotNullWhen(true)] out UpdateFunctionWriteMemory? value)
    {
        value = this.Value as UpdateFunctionWriteMemory;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="BemInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (UpdateFunctionExtract value) =&gt; {...},
    ///     (UpdateFunctionClassify value) =&gt; {...},
    ///     (UpdateFunctionSend value) =&gt; {...},
    ///     (UpdateFunctionSplit value) =&gt; {...},
    ///     (UpdateFunctionJoin value) =&gt; {...},
    ///     (UpdateFunctionPayloadShaping value) =&gt; {...},
    ///     (UpdateFunctionEnrich value) =&gt; {...},
    ///     (UpdateFunctionParse value) =&gt; {...},
    ///     (UpdateFunctionRender value) =&gt; {...},
    ///     (UpdateFunctionEvaluation value) =&gt; {...},
    ///     (UpdateFunctionReadMemory value) =&gt; {...},
    ///     (UpdateFunctionWriteMemory value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<UpdateFunctionExtract> extract,
        Action<UpdateFunctionClassify> classify,
        Action<UpdateFunctionSend> send,
        Action<UpdateFunctionSplit> split,
        Action<UpdateFunctionJoin> join,
        Action<UpdateFunctionPayloadShaping> payloadShaping,
        Action<UpdateFunctionEnrich> enrich,
        Action<UpdateFunctionParse> parse,
        Action<UpdateFunctionRender> render,
        Action<UpdateFunctionEvaluation> evaluation,
        Action<UpdateFunctionReadMemory> readMemory,
        Action<UpdateFunctionWriteMemory> writeMemory
    )
    {
        switch (this.Value)
        {
            case UpdateFunctionExtract value:
                extract(value);
                break;
            case UpdateFunctionClassify value:
                classify(value);
                break;
            case UpdateFunctionSend value:
                send(value);
                break;
            case UpdateFunctionSplit value:
                split(value);
                break;
            case UpdateFunctionJoin value:
                join(value);
                break;
            case UpdateFunctionPayloadShaping value:
                payloadShaping(value);
                break;
            case UpdateFunctionEnrich value:
                enrich(value);
                break;
            case UpdateFunctionParse value:
                parse(value);
                break;
            case UpdateFunctionRender value:
                render(value);
                break;
            case UpdateFunctionEvaluation value:
                evaluation(value);
                break;
            case UpdateFunctionReadMemory value:
                readMemory(value);
                break;
            case UpdateFunctionWriteMemory value:
                writeMemory(value);
                break;
            default:
                throw new BemInvalidDataException(
                    "Data did not match any variant of UpdateFunction"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="BemInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (UpdateFunctionExtract value) =&gt; {...},
    ///     (UpdateFunctionClassify value) =&gt; {...},
    ///     (UpdateFunctionSend value) =&gt; {...},
    ///     (UpdateFunctionSplit value) =&gt; {...},
    ///     (UpdateFunctionJoin value) =&gt; {...},
    ///     (UpdateFunctionPayloadShaping value) =&gt; {...},
    ///     (UpdateFunctionEnrich value) =&gt; {...},
    ///     (UpdateFunctionParse value) =&gt; {...},
    ///     (UpdateFunctionRender value) =&gt; {...},
    ///     (UpdateFunctionEvaluation value) =&gt; {...},
    ///     (UpdateFunctionReadMemory value) =&gt; {...},
    ///     (UpdateFunctionWriteMemory value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<UpdateFunctionExtract, T> extract,
        Func<UpdateFunctionClassify, T> classify,
        Func<UpdateFunctionSend, T> send,
        Func<UpdateFunctionSplit, T> split,
        Func<UpdateFunctionJoin, T> join,
        Func<UpdateFunctionPayloadShaping, T> payloadShaping,
        Func<UpdateFunctionEnrich, T> enrich,
        Func<UpdateFunctionParse, T> parse,
        Func<UpdateFunctionRender, T> render,
        Func<UpdateFunctionEvaluation, T> evaluation,
        Func<UpdateFunctionReadMemory, T> readMemory,
        Func<UpdateFunctionWriteMemory, T> writeMemory
    )
    {
        return this.Value switch
        {
            UpdateFunctionExtract value => extract(value),
            UpdateFunctionClassify value => classify(value),
            UpdateFunctionSend value => send(value),
            UpdateFunctionSplit value => split(value),
            UpdateFunctionJoin value => join(value),
            UpdateFunctionPayloadShaping value => payloadShaping(value),
            UpdateFunctionEnrich value => enrich(value),
            UpdateFunctionParse value => parse(value),
            UpdateFunctionRender value => render(value),
            UpdateFunctionEvaluation value => evaluation(value),
            UpdateFunctionReadMemory value => readMemory(value),
            UpdateFunctionWriteMemory value => writeMemory(value),
            _ => throw new BemInvalidDataException(
                "Data did not match any variant of UpdateFunction"
            ),
        };
    }

    public static implicit operator UpdateFunction(UpdateFunctionExtract value) => new(value);

    public static implicit operator UpdateFunction(UpdateFunctionClassify value) => new(value);

    public static implicit operator UpdateFunction(UpdateFunctionSend value) => new(value);

    public static implicit operator UpdateFunction(UpdateFunctionSplit value) => new(value);

    public static implicit operator UpdateFunction(UpdateFunctionJoin value) => new(value);

    public static implicit operator UpdateFunction(UpdateFunctionPayloadShaping value) =>
        new(value);

    public static implicit operator UpdateFunction(UpdateFunctionEnrich value) => new(value);

    public static implicit operator UpdateFunction(UpdateFunctionParse value) => new(value);

    public static implicit operator UpdateFunction(UpdateFunctionRender value) => new(value);

    public static implicit operator UpdateFunction(UpdateFunctionEvaluation value) => new(value);

    public static implicit operator UpdateFunction(UpdateFunctionReadMemory value) => new(value);

    public static implicit operator UpdateFunction(UpdateFunctionWriteMemory value) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="BemInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new BemInvalidDataException("Data did not match any variant of UpdateFunction");
        }
        this.Switch(
            (extract) => extract.Validate(),
            (classify) => classify.Validate(),
            (send) => send.Validate(),
            (split) => split.Validate(),
            (join) => join.Validate(),
            (payloadShaping) => payloadShaping.Validate(),
            (enrich) => enrich.Validate(),
            (parse) => parse.Validate(),
            (render) => render.Validate(),
            (evaluation) => evaluation.Validate(),
            (readMemory) => readMemory.Validate(),
            (writeMemory) => writeMemory.Validate()
        );
    }

    public virtual bool Equals(UpdateFunction? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            UpdateFunctionExtract _ => 0,
            UpdateFunctionClassify _ => 1,
            UpdateFunctionSend _ => 2,
            UpdateFunctionSplit _ => 3,
            UpdateFunctionJoin _ => 4,
            UpdateFunctionPayloadShaping _ => 5,
            UpdateFunctionEnrich _ => 6,
            UpdateFunctionParse _ => 7,
            UpdateFunctionRender _ => 8,
            UpdateFunctionEvaluation _ => 9,
            UpdateFunctionReadMemory _ => 10,
            UpdateFunctionWriteMemory _ => 11,
            _ => -1,
        };
    }
}

sealed class UpdateFunctionConverter : JsonConverter<UpdateFunction>
{
    public override UpdateFunction? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? type;
        try
        {
            type = element.GetProperty("type").GetString();
        }
        catch
        {
            type = null;
        }

        switch (type)
        {
            case "extract":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UpdateFunctionExtract>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "classify":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UpdateFunctionClassify>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "send":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UpdateFunctionSend>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "split":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UpdateFunctionSplit>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "join":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UpdateFunctionJoin>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "payload_shaping":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UpdateFunctionPayloadShaping>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "enrich":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UpdateFunctionEnrich>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "parse":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UpdateFunctionParse>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "render":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UpdateFunctionRender>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "evaluation":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UpdateFunctionEvaluation>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "read_memory":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UpdateFunctionReadMemory>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "write_memory":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UpdateFunctionWriteMemory>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new UpdateFunction(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        UpdateFunction value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(typeof(JsonModelConverter<UpdateFunctionExtract, UpdateFunctionExtractFromRaw>))]
public sealed record class UpdateFunctionExtract : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Display name of function. Human-readable name to help you identify the function.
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

    /// <summary>
    /// Whether bounding box extraction is enabled. Applies to vision input types
    /// (pdf, png, jpeg, heic, heif, webp) that dispatch through the analyze path.
    /// When true, the function returns the document regions (page, coordinates) from
    /// which each field was extracted. Enabling this automatically configures the
    /// function to use the bounding box model. Disabling resets to the default.
    /// </summary>
    public bool? EnableBoundingBoxes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("enableBoundingBoxes");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("enableBoundingBoxes", value);
        }
    }

    /// <summary>
    /// Name of function. Must be UNIQUE on a per-environment basis.
    /// </summary>
    public string? FunctionName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("functionName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("functionName", value);
        }
    }

    /// <summary>
    /// Desired output structure defined in standard JSON Schema convention.
    /// </summary>
    public JsonElement? OutputSchema
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>("outputSchema");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("outputSchema", value);
        }
    }

    /// <summary>
    /// Name of output schema object.
    /// </summary>
    public string? OutputSchemaName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("outputSchemaName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("outputSchemaName", value);
        }
    }

    /// <summary>
    /// Whether super extract is enabled. When true, a PDF of five or more pages
    /// is extracted in page chunks, and each chunk runs with context read from the
    /// whole document. A PDF too short to split, an output schema with no top-level
    /// array field, any other file type, and a function with `enableBoundingBoxes`
    /// set all extract on the standard path instead.
    /// </summary>
    public bool? SuperExtract
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("superExtract");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("superExtract", value);
        }
    }

    /// <summary>
    /// Whether tabular chunking is enabled. When true, tables in CSV/Excel files
    /// are processed in row batches rather than all at once.
    /// </summary>
    public bool? TabularChunkingEnabled
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("tabularChunkingEnabled");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("tabularChunkingEnabled", value);
        }
    }

    /// <summary>
    /// Array of tags to categorize and organize functions.
    /// </summary>
    public IReadOnlyList<string>? Tags
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("tags");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "tags",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("extract")))
        {
            throw new BemInvalidDataException("Invalid value given for constant");
        }
        _ = this.DisplayName;
        _ = this.EnableBoundingBoxes;
        _ = this.FunctionName;
        _ = this.OutputSchema;
        _ = this.OutputSchemaName;
        _ = this.SuperExtract;
        _ = this.TabularChunkingEnabled;
        _ = this.Tags;
    }

    public UpdateFunctionExtract()
    {
        this.Type = JsonSerializer.SerializeToElement("extract");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpdateFunctionExtract(UpdateFunctionExtract updateFunctionExtract)
        : base(updateFunctionExtract) { }
#pragma warning restore CS8618

    public UpdateFunctionExtract(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("extract");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpdateFunctionExtract(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpdateFunctionExtractFromRaw.FromRawUnchecked"/>
    public static UpdateFunctionExtract FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpdateFunctionExtractFromRaw : IFromRawJson<UpdateFunctionExtract>
{
    /// <inheritdoc/>
    public UpdateFunctionExtract FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpdateFunctionExtract.FromRawUnchecked(rawData);
}

/// <summary>
/// V3 create/update variants of the shared function payloads.
///
/// <para>The V3 Functions API no longer accepts the legacy `transform` or `analyze`
/// function types when creating new functions or updating existing ones — both have
/// been unified under `extract`. Existing functions of those types remain readable
/// and callable via V3, so the V3 read-side unions still include `transform` and
/// `analyze` variants.</para>
///
/// <para>The V3 API also exposes `classify` in place of the legacy `route` type on
/// create/update, with `classifications` in place of `routes`. Read-side `ClassifyFunction`
/// / `ClassifyFunctionVersion` / `ClassificationList` are defined in the shared
/// functions models and used by both the V2 and V3 response unions (existing classify
/// functions are returned from V2 GET endpoints verbatim).V3 wire form of the classify
/// function upsert payload.</para>
/// </summary>
[JsonConverter(typeof(JsonModelConverter<UpdateFunctionClassify, UpdateFunctionClassifyFromRaw>))]
public sealed record class UpdateFunctionClassify : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// List of classifications a classify function can produce. Shares the underlying
    /// route list shape.
    /// </summary>
    public IReadOnlyList<ClassificationListItem>? Classifications
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<ClassificationListItem>>(
                "classifications"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<ClassificationListItem>?>(
                "classifications",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Description of classifier. Can be used to provide additional context on classifier's
    /// purpose and expected inputs.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("description", value);
        }
    }

    /// <summary>
    /// Display name of function. Human-readable name to help you identify the function.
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

    /// <summary>
    /// Name of function. Must be UNIQUE on a per-environment basis.
    /// </summary>
    public string? FunctionName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("functionName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("functionName", value);
        }
    }

    /// <summary>
    /// When true, image and PDF inputs are sent directly to the model for routing
    /// instead of being OCR'd to text first. Defaults to true for new classify functions
    /// and false for the legacy route type.
    /// </summary>
    public bool? NativeVisualInput
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("nativeVisualInput");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("nativeVisualInput", value);
        }
    }

    /// <summary>
    /// Array of tags to categorize and organize functions.
    /// </summary>
    public IReadOnlyList<string>? Tags
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("tags");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "tags",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("classify")))
        {
            throw new BemInvalidDataException("Invalid value given for constant");
        }
        foreach (var item in this.Classifications ?? [])
        {
            item.Validate();
        }
        _ = this.Description;
        _ = this.DisplayName;
        _ = this.FunctionName;
        _ = this.NativeVisualInput;
        _ = this.Tags;
    }

    public UpdateFunctionClassify()
    {
        this.Type = JsonSerializer.SerializeToElement("classify");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpdateFunctionClassify(UpdateFunctionClassify updateFunctionClassify)
        : base(updateFunctionClassify) { }
#pragma warning restore CS8618

    public UpdateFunctionClassify(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("classify");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpdateFunctionClassify(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpdateFunctionClassifyFromRaw.FromRawUnchecked"/>
    public static UpdateFunctionClassify FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpdateFunctionClassifyFromRaw : IFromRawJson<UpdateFunctionClassify>
{
    /// <inheritdoc/>
    public UpdateFunctionClassify FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpdateFunctionClassify.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<UpdateFunctionSend, UpdateFunctionSendFromRaw>))]
public sealed record class UpdateFunctionSend : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Destination type for a Send function.
    /// </summary>
    public ApiEnum<string, SendDestinationType>? DestinationType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, SendDestinationType>>(
                "destinationType"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("destinationType", value);
        }
    }

    /// <summary>
    /// Display name of function. Human-readable name to help you identify the function.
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

    /// <summary>
    /// Name of function. Must be UNIQUE on a per-environment basis.
    /// </summary>
    public string? FunctionName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("functionName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("functionName", value);
        }
    }

    /// <summary>
    /// Google Drive folder ID. Required when destinationType is google_drive. Managed
    /// via Paragon OAuth.
    /// </summary>
    public string? GoogleDriveFolderID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("googleDriveFolderId");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("googleDriveFolderId", value);
        }
    }

    /// <summary>
    /// S3 bucket to upload the payload to. Required when destinationType is s3.
    /// </summary>
    public string? S3Bucket
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("s3Bucket");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("s3Bucket", value);
        }
    }

    /// <summary>
    /// Optional S3 key prefix (folder path).
    /// </summary>
    public string? S3Prefix
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("s3Prefix");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("s3Prefix", value);
        }
    }

    /// <summary>
    /// Array of tags to categorize and organize functions.
    /// </summary>
    public IReadOnlyList<string>? Tags
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("tags");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "tags",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Whether to sign webhook deliveries with an HMAC-SHA256 `bem-signature` header.
    /// Defaults to `true` when omitted — signing is on by default for new send functions.
    /// Set explicitly to `false` to disable.
    /// </summary>
    public bool? WebhookSigningEnabled
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("webhookSigningEnabled");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("webhookSigningEnabled", value);
        }
    }

    /// <summary>
    /// Webhook URL to POST the payload to. Required when destinationType is webhook.
    /// </summary>
    public string? WebhookUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("webhookUrl");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("webhookUrl", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("send")))
        {
            throw new BemInvalidDataException("Invalid value given for constant");
        }
        this.DestinationType?.Validate();
        _ = this.DisplayName;
        _ = this.FunctionName;
        _ = this.GoogleDriveFolderID;
        _ = this.S3Bucket;
        _ = this.S3Prefix;
        _ = this.Tags;
        _ = this.WebhookSigningEnabled;
        _ = this.WebhookUrl;
    }

    public UpdateFunctionSend()
    {
        this.Type = JsonSerializer.SerializeToElement("send");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpdateFunctionSend(UpdateFunctionSend updateFunctionSend)
        : base(updateFunctionSend) { }
#pragma warning restore CS8618

    public UpdateFunctionSend(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("send");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpdateFunctionSend(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpdateFunctionSendFromRaw.FromRawUnchecked"/>
    public static UpdateFunctionSend FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpdateFunctionSendFromRaw : IFromRawJson<UpdateFunctionSend>
{
    /// <inheritdoc/>
    public UpdateFunctionSend FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpdateFunctionSend.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<UpdateFunctionSplit, UpdateFunctionSplitFromRaw>))]
public sealed record class UpdateFunctionSplit : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Display name of function. Human-readable name to help you identify the function.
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

    /// <summary>
    /// Name of function. Must be UNIQUE on a per-environment basis.
    /// </summary>
    public string? FunctionName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("functionName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("functionName", value);
        }
    }

    public UpdateFunctionSplitPrintPageSplitConfig? PrintPageSplitConfig
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<UpdateFunctionSplitPrintPageSplitConfig>(
                "printPageSplitConfig"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("printPageSplitConfig", value);
        }
    }

    public UpdateFunctionSplitSemanticPageSplitConfig? SemanticPageSplitConfig
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<UpdateFunctionSplitSemanticPageSplitConfig>(
                "semanticPageSplitConfig"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("semanticPageSplitConfig", value);
        }
    }

    public ApiEnum<string, UpdateFunctionSplitSplitType>? SplitType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, UpdateFunctionSplitSplitType>>(
                "splitType"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("splitType", value);
        }
    }

    /// <summary>
    /// Array of tags to categorize and organize functions.
    /// </summary>
    public IReadOnlyList<string>? Tags
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("tags");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "tags",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("split")))
        {
            throw new BemInvalidDataException("Invalid value given for constant");
        }
        _ = this.DisplayName;
        _ = this.FunctionName;
        this.PrintPageSplitConfig?.Validate();
        this.SemanticPageSplitConfig?.Validate();
        this.SplitType?.Validate();
        _ = this.Tags;
    }

    public UpdateFunctionSplit()
    {
        this.Type = JsonSerializer.SerializeToElement("split");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpdateFunctionSplit(UpdateFunctionSplit updateFunctionSplit)
        : base(updateFunctionSplit) { }
#pragma warning restore CS8618

    public UpdateFunctionSplit(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("split");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpdateFunctionSplit(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpdateFunctionSplitFromRaw.FromRawUnchecked"/>
    public static UpdateFunctionSplit FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpdateFunctionSplitFromRaw : IFromRawJson<UpdateFunctionSplit>
{
    /// <inheritdoc/>
    public UpdateFunctionSplit FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpdateFunctionSplit.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        UpdateFunctionSplitPrintPageSplitConfig,
        UpdateFunctionSplitPrintPageSplitConfigFromRaw
    >)
)]
public sealed record class UpdateFunctionSplitPrintPageSplitConfig : JsonModel
{
    public string? NextFunctionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("nextFunctionID");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("nextFunctionID", value);
        }
    }

    public string? NextFunctionName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("nextFunctionName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("nextFunctionName", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.NextFunctionID;
        _ = this.NextFunctionName;
    }

    public UpdateFunctionSplitPrintPageSplitConfig() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpdateFunctionSplitPrintPageSplitConfig(
        UpdateFunctionSplitPrintPageSplitConfig updateFunctionSplitPrintPageSplitConfig
    )
        : base(updateFunctionSplitPrintPageSplitConfig) { }
#pragma warning restore CS8618

    public UpdateFunctionSplitPrintPageSplitConfig(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpdateFunctionSplitPrintPageSplitConfig(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpdateFunctionSplitPrintPageSplitConfigFromRaw.FromRawUnchecked"/>
    public static UpdateFunctionSplitPrintPageSplitConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpdateFunctionSplitPrintPageSplitConfigFromRaw
    : IFromRawJson<UpdateFunctionSplitPrintPageSplitConfig>
{
    /// <inheritdoc/>
    public UpdateFunctionSplitPrintPageSplitConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpdateFunctionSplitPrintPageSplitConfig.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        UpdateFunctionSplitSemanticPageSplitConfig,
        UpdateFunctionSplitSemanticPageSplitConfigFromRaw
    >)
)]
public sealed record class UpdateFunctionSplitSemanticPageSplitConfig : JsonModel
{
    public IReadOnlyList<SplitFunctionSemanticPageItemClass>? ItemClasses
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SplitFunctionSemanticPageItemClass>
            >("itemClasses");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<SplitFunctionSemanticPageItemClass>?>(
                "itemClasses",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.ItemClasses ?? [])
        {
            item.Validate();
        }
    }

    public UpdateFunctionSplitSemanticPageSplitConfig() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpdateFunctionSplitSemanticPageSplitConfig(
        UpdateFunctionSplitSemanticPageSplitConfig updateFunctionSplitSemanticPageSplitConfig
    )
        : base(updateFunctionSplitSemanticPageSplitConfig) { }
#pragma warning restore CS8618

    public UpdateFunctionSplitSemanticPageSplitConfig(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpdateFunctionSplitSemanticPageSplitConfig(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpdateFunctionSplitSemanticPageSplitConfigFromRaw.FromRawUnchecked"/>
    public static UpdateFunctionSplitSemanticPageSplitConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpdateFunctionSplitSemanticPageSplitConfigFromRaw
    : IFromRawJson<UpdateFunctionSplitSemanticPageSplitConfig>
{
    /// <inheritdoc/>
    public UpdateFunctionSplitSemanticPageSplitConfig FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpdateFunctionSplitSemanticPageSplitConfig.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(UpdateFunctionSplitSplitTypeConverter))]
public enum UpdateFunctionSplitSplitType
{
    PrintPage,
    SemanticPage,
}

sealed class UpdateFunctionSplitSplitTypeConverter : JsonConverter<UpdateFunctionSplitSplitType>
{
    public override UpdateFunctionSplitSplitType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "print_page" => UpdateFunctionSplitSplitType.PrintPage,
            "semantic_page" => UpdateFunctionSplitSplitType.SemanticPage,
            _ => (UpdateFunctionSplitSplitType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UpdateFunctionSplitSplitType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                UpdateFunctionSplitSplitType.PrintPage => "print_page",
                UpdateFunctionSplitSplitType.SemanticPage => "semantic_page",
                _ => throw new BemInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<UpdateFunctionJoin, UpdateFunctionJoinFromRaw>))]
public sealed record class UpdateFunctionJoin : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Description of join function.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("description", value);
        }
    }

    /// <summary>
    /// Display name of function. Human-readable name to help you identify the function.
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

    /// <summary>
    /// Name of function. Must be UNIQUE on a per-environment basis.
    /// </summary>
    public string? FunctionName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("functionName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("functionName", value);
        }
    }

    /// <summary>
    /// The type of join to perform.
    /// </summary>
    public ApiEnum<string, UpdateFunctionJoinJoinType>? JoinType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, UpdateFunctionJoinJoinType>>(
                "joinType"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("joinType", value);
        }
    }

    /// <summary>
    /// Desired output structure defined in standard JSON Schema convention.
    /// </summary>
    public JsonElement? OutputSchema
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>("outputSchema");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("outputSchema", value);
        }
    }

    /// <summary>
    /// Name of output schema object.
    /// </summary>
    public string? OutputSchemaName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("outputSchemaName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("outputSchemaName", value);
        }
    }

    /// <summary>
    /// Array of tags to categorize and organize functions.
    /// </summary>
    public IReadOnlyList<string>? Tags
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("tags");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "tags",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("join")))
        {
            throw new BemInvalidDataException("Invalid value given for constant");
        }
        _ = this.Description;
        _ = this.DisplayName;
        _ = this.FunctionName;
        this.JoinType?.Validate();
        _ = this.OutputSchema;
        _ = this.OutputSchemaName;
        _ = this.Tags;
    }

    public UpdateFunctionJoin()
    {
        this.Type = JsonSerializer.SerializeToElement("join");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpdateFunctionJoin(UpdateFunctionJoin updateFunctionJoin)
        : base(updateFunctionJoin) { }
#pragma warning restore CS8618

    public UpdateFunctionJoin(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("join");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpdateFunctionJoin(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpdateFunctionJoinFromRaw.FromRawUnchecked"/>
    public static UpdateFunctionJoin FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpdateFunctionJoinFromRaw : IFromRawJson<UpdateFunctionJoin>
{
    /// <inheritdoc/>
    public UpdateFunctionJoin FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpdateFunctionJoin.FromRawUnchecked(rawData);
}

/// <summary>
/// The type of join to perform.
/// </summary>
[JsonConverter(typeof(UpdateFunctionJoinJoinTypeConverter))]
public enum UpdateFunctionJoinJoinType
{
    Standard,
}

sealed class UpdateFunctionJoinJoinTypeConverter : JsonConverter<UpdateFunctionJoinJoinType>
{
    public override UpdateFunctionJoinJoinType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "standard" => UpdateFunctionJoinJoinType.Standard,
            _ => (UpdateFunctionJoinJoinType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UpdateFunctionJoinJoinType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                UpdateFunctionJoinJoinType.Standard => "standard",
                _ => throw new BemInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// A function that transforms and customizes input payloads using JMESPath expressions.
/// Payload shaping allows you to extract specific data, perform calculations, and
/// reshape complex input structures into simplified, standardized output formats
/// tailored to your downstream systems or business requirements.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<UpdateFunctionPayloadShaping, UpdateFunctionPayloadShapingFromRaw>)
)]
public sealed record class UpdateFunctionPayloadShaping : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Display name of function. Human-readable name to help you identify the function.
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

    /// <summary>
    /// Name of function. Must be UNIQUE on a per-environment basis.
    /// </summary>
    public string? FunctionName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("functionName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("functionName", value);
        }
    }

    /// <summary>
    /// JMESPath expression that defines how to transform and customize the input
    /// payload structure. Payload shaping allows you to extract, reshape, and reorganize
    /// data from complex input payloads into a simplified, standardized output format.
    /// Use JMESPath syntax to select specific fields, perform calculations, and create
    /// new data structures tailored to your needs.
    /// </summary>
    public string? ShapingSchema
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("shapingSchema");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("shapingSchema", value);
        }
    }

    /// <summary>
    /// Array of tags to categorize and organize functions.
    /// </summary>
    public IReadOnlyList<string>? Tags
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("tags");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "tags",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("payload_shaping"))
        )
        {
            throw new BemInvalidDataException("Invalid value given for constant");
        }
        _ = this.DisplayName;
        _ = this.FunctionName;
        _ = this.ShapingSchema;
        _ = this.Tags;
    }

    public UpdateFunctionPayloadShaping()
    {
        this.Type = JsonSerializer.SerializeToElement("payload_shaping");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpdateFunctionPayloadShaping(UpdateFunctionPayloadShaping updateFunctionPayloadShaping)
        : base(updateFunctionPayloadShaping) { }
#pragma warning restore CS8618

    public UpdateFunctionPayloadShaping(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("payload_shaping");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpdateFunctionPayloadShaping(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpdateFunctionPayloadShapingFromRaw.FromRawUnchecked"/>
    public static UpdateFunctionPayloadShaping FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpdateFunctionPayloadShapingFromRaw : IFromRawJson<UpdateFunctionPayloadShaping>
{
    /// <inheritdoc/>
    public UpdateFunctionPayloadShaping FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpdateFunctionPayloadShaping.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<UpdateFunctionEnrich, UpdateFunctionEnrichFromRaw>))]
public sealed record class UpdateFunctionEnrich : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Configuration for an enrich function.
    ///
    /// <para>**How Enrich Functions Work:**</para>
    ///
    /// <para>Enrich functions augment JSON input with data from external sources.
    /// They take JSON input (typically from a previous function), extract specified
    /// fields, fetch or search for matching data, and inject the results back into
    /// the JSON.</para>
    ///
    /// <para>**Data Sources:** - **Collections** (`source: "collection"`): Vector/keyword
    /// search against a BEM collection. Best for semantic matching against pre-indexed
    /// documents. - **Endpoints** (`source: "endpoint"`): HTTP call to any user-provided
    /// REST API. Best for looking up live data from CRMs, ERPs, or other external
    /// systems. Optionally uses LLM agent reasoning to rank candidates returned
    /// by the endpoint.</para>
    ///
    /// <para>**Input Requirements:** - Must receive JSON input (typically from a
    /// previous function's output)</para>
    ///
    /// <para>**Example Use Cases:** - Match product descriptions to SKU codes from
    /// a product catalog collection - Enrich customer data with account details
    /// from a CRM endpoint - Use LLM agent reasoning to fuzzy-match line item descriptions
    /// to catalog products</para>
    ///
    /// <para>**Configuration:** - Define named endpoints (for endpoint-source steps)
    /// - Define one or more enrichment steps; steps are executed sequentially</para>
    /// </summary>
    public EnrichConfig? Config
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<EnrichConfig>("config");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("config", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("enrich")))
        {
            throw new BemInvalidDataException("Invalid value given for constant");
        }
        this.Config?.Validate();
    }

    public UpdateFunctionEnrich()
    {
        this.Type = JsonSerializer.SerializeToElement("enrich");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpdateFunctionEnrich(UpdateFunctionEnrich updateFunctionEnrich)
        : base(updateFunctionEnrich) { }
#pragma warning restore CS8618

    public UpdateFunctionEnrich(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("enrich");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpdateFunctionEnrich(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpdateFunctionEnrichFromRaw.FromRawUnchecked"/>
    public static UpdateFunctionEnrich FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpdateFunctionEnrichFromRaw : IFromRawJson<UpdateFunctionEnrich>
{
    /// <inheritdoc/>
    public UpdateFunctionEnrich FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpdateFunctionEnrich.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<UpdateFunctionParse, UpdateFunctionParseFromRaw>))]
public sealed record class UpdateFunctionParse : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Display name of function. Human-readable name to help you identify the function.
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

    /// <summary>
    /// Cross-cutting toggles for Parse functions. Mirrors the `extraConfig` surface
    /// on Extract / Join — separated from `parseConfig` so the per-call Parse output
    /// shape stays distinct from operator-level execution flags.
    /// </summary>
    public ParseExtraFunctionConfig? ExtraConfig
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ParseExtraFunctionConfig>("extraConfig");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("extraConfig", value);
        }
    }

    /// <summary>
    /// Name of function. Must be UNIQUE on a per-environment basis.
    /// </summary>
    public string? FunctionName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("functionName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("functionName", value);
        }
    }

    /// <summary>
    /// Per-version configuration for a Parse function.
    ///
    /// <para>Parse renders document pages (PDF, image) via vision LLM and emits structured
    /// JSON. The two toggles below independently control entity extraction (a per-call
    /// output concern) and cross-document memory linking (an environment-wide concern).</para>
    /// </summary>
    public ParseConfig? ParseConfig
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ParseConfig>("parseConfig");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("parseConfig", value);
        }
    }

    /// <summary>
    /// Array of tags to categorize and organize functions.
    /// </summary>
    public IReadOnlyList<string>? Tags
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("tags");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "tags",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("parse")))
        {
            throw new BemInvalidDataException("Invalid value given for constant");
        }
        _ = this.DisplayName;
        this.ExtraConfig?.Validate();
        _ = this.FunctionName;
        this.ParseConfig?.Validate();
        _ = this.Tags;
    }

    public UpdateFunctionParse()
    {
        this.Type = JsonSerializer.SerializeToElement("parse");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpdateFunctionParse(UpdateFunctionParse updateFunctionParse)
        : base(updateFunctionParse) { }
#pragma warning restore CS8618

    public UpdateFunctionParse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("parse");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpdateFunctionParse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpdateFunctionParseFromRaw.FromRawUnchecked"/>
    public static UpdateFunctionParse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpdateFunctionParseFromRaw : IFromRawJson<UpdateFunctionParse>
{
    /// <inheritdoc/>
    public UpdateFunctionParse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpdateFunctionParse.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<UpdateFunctionRender, UpdateFunctionRenderFromRaw>))]
public sealed record class UpdateFunctionRender : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Display name of function. Human-readable name to help you identify the function.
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

    /// <summary>
    /// Name of function. Must be UNIQUE on a per-environment basis.
    /// </summary>
    public string? FunctionName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("functionName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("functionName", value);
        }
    }

    /// <summary>
    /// Request-side render configuration. Carries the template document as base64-encoded
    /// `.docx` bytes: the server validates them, stores the template, and derives
    /// the placeholder/style-id contract at create/update time, so clients never
    /// submit `placeholders` or `styleIds`. The response shape (`RenderConfig`) returns
    /// the derived contract.
    /// </summary>
    public RenderConfigInput? RenderConfig
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<RenderConfigInput>("renderConfig");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("renderConfig", value);
        }
    }

    /// <summary>
    /// Array of tags to categorize and organize functions.
    /// </summary>
    public IReadOnlyList<string>? Tags
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("tags");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "tags",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("render")))
        {
            throw new BemInvalidDataException("Invalid value given for constant");
        }
        _ = this.DisplayName;
        _ = this.FunctionName;
        this.RenderConfig?.Validate();
        _ = this.Tags;
    }

    public UpdateFunctionRender()
    {
        this.Type = JsonSerializer.SerializeToElement("render");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpdateFunctionRender(UpdateFunctionRender updateFunctionRender)
        : base(updateFunctionRender) { }
#pragma warning restore CS8618

    public UpdateFunctionRender(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("render");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpdateFunctionRender(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpdateFunctionRenderFromRaw.FromRawUnchecked"/>
    public static UpdateFunctionRender FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpdateFunctionRenderFromRaw : IFromRawJson<UpdateFunctionRender>
{
    /// <inheritdoc/>
    public UpdateFunctionRender FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpdateFunctionRender.FromRawUnchecked(rawData);
}

/// <summary>
/// A function that grades another function's output against schema-defined ground
/// truth signals (confidence, hallucination detection, relevance).
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<UpdateFunctionEvaluation, UpdateFunctionEvaluationFromRaw>)
)]
public sealed record class UpdateFunctionEvaluation : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Display name of function. Human-readable name to help you identify the function.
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

    /// <summary>
    /// Name of function. Must be UNIQUE on a per-environment basis.
    /// </summary>
    public string? FunctionName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("functionName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("functionName", value);
        }
    }

    /// <summary>
    /// Array of tags to categorize and organize functions.
    /// </summary>
    public IReadOnlyList<string>? Tags
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("tags");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "tags",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("evaluation")))
        {
            throw new BemInvalidDataException("Invalid value given for constant");
        }
        _ = this.DisplayName;
        _ = this.FunctionName;
        _ = this.Tags;
    }

    public UpdateFunctionEvaluation()
    {
        this.Type = JsonSerializer.SerializeToElement("evaluation");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpdateFunctionEvaluation(UpdateFunctionEvaluation updateFunctionEvaluation)
        : base(updateFunctionEvaluation) { }
#pragma warning restore CS8618

    public UpdateFunctionEvaluation(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("evaluation");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpdateFunctionEvaluation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpdateFunctionEvaluationFromRaw.FromRawUnchecked"/>
    public static UpdateFunctionEvaluation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpdateFunctionEvaluationFromRaw : IFromRawJson<UpdateFunctionEvaluation>
{
    /// <inheritdoc/>
    public UpdateFunctionEvaluation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpdateFunctionEvaluation.FromRawUnchecked(rawData);
}

/// <summary>
/// A function that reads Structured Memory into a workflow. It has no configuration.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<UpdateFunctionReadMemory, UpdateFunctionReadMemoryFromRaw>)
)]
public sealed record class UpdateFunctionReadMemory : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Display name of function. Human-readable name to help you identify the function.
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

    /// <summary>
    /// Name of function. Must be UNIQUE on a per-environment basis.
    /// </summary>
    public string? FunctionName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("functionName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("functionName", value);
        }
    }

    /// <summary>
    /// Array of tags to categorize and organize functions.
    /// </summary>
    public IReadOnlyList<string>? Tags
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("tags");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "tags",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("read_memory")))
        {
            throw new BemInvalidDataException("Invalid value given for constant");
        }
        _ = this.DisplayName;
        _ = this.FunctionName;
        _ = this.Tags;
    }

    public UpdateFunctionReadMemory()
    {
        this.Type = JsonSerializer.SerializeToElement("read_memory");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpdateFunctionReadMemory(UpdateFunctionReadMemory updateFunctionReadMemory)
        : base(updateFunctionReadMemory) { }
#pragma warning restore CS8618

    public UpdateFunctionReadMemory(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("read_memory");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpdateFunctionReadMemory(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpdateFunctionReadMemoryFromRaw.FromRawUnchecked"/>
    public static UpdateFunctionReadMemory FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpdateFunctionReadMemoryFromRaw : IFromRawJson<UpdateFunctionReadMemory>
{
    /// <inheritdoc/>
    public UpdateFunctionReadMemory FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpdateFunctionReadMemory.FromRawUnchecked(rawData);
}

/// <summary>
/// A function that saves an Extract output as a Structured Memory entry.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<UpdateFunctionWriteMemory, UpdateFunctionWriteMemoryFromRaw>)
)]
public sealed record class UpdateFunctionWriteMemory : JsonModel
{
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Display name of function. Human-readable name to help you identify the function.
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

    /// <summary>
    /// Name of function. Must be UNIQUE on a per-environment basis.
    /// </summary>
    public string? FunctionName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("functionName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("functionName", value);
        }
    }

    /// <summary>
    /// Array of tags to categorize and organize functions.
    /// </summary>
    public IReadOnlyList<string>? Tags
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("tags");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "tags",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The kind and kind version the function saves entries under. Omit it to keep
    /// the current ones.
    /// </summary>
    public WriteMemoryConfig? WriteMemoryConfig
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<WriteMemoryConfig>("writeMemoryConfig");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("writeMemoryConfig", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("write_memory")))
        {
            throw new BemInvalidDataException("Invalid value given for constant");
        }
        _ = this.DisplayName;
        _ = this.FunctionName;
        _ = this.Tags;
        this.WriteMemoryConfig?.Validate();
    }

    public UpdateFunctionWriteMemory()
    {
        this.Type = JsonSerializer.SerializeToElement("write_memory");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpdateFunctionWriteMemory(UpdateFunctionWriteMemory updateFunctionWriteMemory)
        : base(updateFunctionWriteMemory) { }
#pragma warning restore CS8618

    public UpdateFunctionWriteMemory(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("write_memory");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpdateFunctionWriteMemory(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpdateFunctionWriteMemoryFromRaw.FromRawUnchecked"/>
    public static UpdateFunctionWriteMemory FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpdateFunctionWriteMemoryFromRaw : IFromRawJson<UpdateFunctionWriteMemory>
{
    /// <inheritdoc/>
    public UpdateFunctionWriteMemory FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpdateFunctionWriteMemory.FromRawUnchecked(rawData);
}
