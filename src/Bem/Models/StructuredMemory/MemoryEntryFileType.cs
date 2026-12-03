using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bem.Exceptions;

namespace Bem.Models.StructuredMemory;

/// <summary>
/// Type of an entry file. bem can add types to this list.
/// </summary>
[JsonConverter(typeof(MemoryEntryFileTypeConverter))]
public enum MemoryEntryFileType
{
    Pdf,
    Png,
    Jpeg,
    Heic,
    Heif,
    Webp,
}

sealed class MemoryEntryFileTypeConverter : JsonConverter<MemoryEntryFileType>
{
    public override MemoryEntryFileType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "pdf" => MemoryEntryFileType.Pdf,
            "png" => MemoryEntryFileType.Png,
            "jpeg" => MemoryEntryFileType.Jpeg,
            "heic" => MemoryEntryFileType.Heic,
            "heif" => MemoryEntryFileType.Heif,
            "webp" => MemoryEntryFileType.Webp,
            _ => (MemoryEntryFileType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        MemoryEntryFileType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                MemoryEntryFileType.Pdf => "pdf",
                MemoryEntryFileType.Png => "png",
                MemoryEntryFileType.Jpeg => "jpeg",
                MemoryEntryFileType.Heic => "heic",
                MemoryEntryFileType.Heif => "heif",
                MemoryEntryFileType.Webp => "webp",
                _ => throw new BemInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
