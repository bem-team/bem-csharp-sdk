using System.Text.Json;
using Bem.Core;
using Bem.Models.StructuredMemory;

namespace Bem.Tests.Models.StructuredMemory;

public class MemoryEntryFileTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MemoryEntryFile
        {
            InputType = MemoryEntryFileType.Pdf,
            DownloadUrl = "https://example.com",
            Name = "name",
        };

        ApiEnum<string, MemoryEntryFileType> expectedInputType = MemoryEntryFileType.Pdf;
        string expectedDownloadUrl = "https://example.com";
        string expectedName = "name";

        Assert.Equal(expectedInputType, model.InputType);
        Assert.Equal(expectedDownloadUrl, model.DownloadUrl);
        Assert.Equal(expectedName, model.Name);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MemoryEntryFile
        {
            InputType = MemoryEntryFileType.Pdf,
            DownloadUrl = "https://example.com",
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MemoryEntryFile>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MemoryEntryFile
        {
            InputType = MemoryEntryFileType.Pdf,
            DownloadUrl = "https://example.com",
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MemoryEntryFile>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, MemoryEntryFileType> expectedInputType = MemoryEntryFileType.Pdf;
        string expectedDownloadUrl = "https://example.com";
        string expectedName = "name";

        Assert.Equal(expectedInputType, deserialized.InputType);
        Assert.Equal(expectedDownloadUrl, deserialized.DownloadUrl);
        Assert.Equal(expectedName, deserialized.Name);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MemoryEntryFile
        {
            InputType = MemoryEntryFileType.Pdf,
            DownloadUrl = "https://example.com",
            Name = "name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MemoryEntryFile { InputType = MemoryEntryFileType.Pdf };

        Assert.Null(model.DownloadUrl);
        Assert.False(model.RawData.ContainsKey("downloadURL"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new MemoryEntryFile { InputType = MemoryEntryFileType.Pdf };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new MemoryEntryFile
        {
            InputType = MemoryEntryFileType.Pdf,

            // Null should be interpreted as omitted for these properties
            DownloadUrl = null,
            Name = null,
        };

        Assert.Null(model.DownloadUrl);
        Assert.False(model.RawData.ContainsKey("downloadURL"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MemoryEntryFile
        {
            InputType = MemoryEntryFileType.Pdf,

            // Null should be interpreted as omitted for these properties
            DownloadUrl = null,
            Name = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MemoryEntryFile
        {
            InputType = MemoryEntryFileType.Pdf,
            DownloadUrl = "https://example.com",
            Name = "name",
        };

        MemoryEntryFile copied = new(model);

        Assert.Equal(model, copied);
    }
}
