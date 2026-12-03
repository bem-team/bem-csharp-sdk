using System.Text.Json;
using Bem.Core;
using Bem.Exceptions;
using Bem.Models.StructuredMemory;

namespace Bem.Tests.Models.StructuredMemory;

public class MemoryEntryFileTypeTest : TestBase
{
    [Theory]
    [InlineData(MemoryEntryFileType.Pdf)]
    [InlineData(MemoryEntryFileType.Png)]
    [InlineData(MemoryEntryFileType.Jpeg)]
    [InlineData(MemoryEntryFileType.Heic)]
    [InlineData(MemoryEntryFileType.Heif)]
    [InlineData(MemoryEntryFileType.Webp)]
    public void Validation_Works(MemoryEntryFileType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MemoryEntryFileType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MemoryEntryFileType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<BemInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(MemoryEntryFileType.Pdf)]
    [InlineData(MemoryEntryFileType.Png)]
    [InlineData(MemoryEntryFileType.Jpeg)]
    [InlineData(MemoryEntryFileType.Heic)]
    [InlineData(MemoryEntryFileType.Heif)]
    [InlineData(MemoryEntryFileType.Webp)]
    public void SerializationRoundtrip_Works(MemoryEntryFileType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MemoryEntryFileType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MemoryEntryFileType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MemoryEntryFileType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MemoryEntryFileType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
