using System;
using System.Text.Json;
using Bem.Core;
using Bem.Models.StructuredMemory;
using Bem.Models.StructuredMemory.Kinds;
using Bem.Models.StructuredMemory.Kinds.Versions;

namespace Bem.Tests.Models.StructuredMemory.Kinds.Versions;

public class MemoryKindVersionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MemoryKindVersion
        {
            ID = "id",
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            KindName = "kindName",
            VersionNum = 0,
            File = new([MemoryEntryFileType.Pdf]),
        };

        string expectedID = "id";
        JsonElement expectedAttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}");
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedKindName = "kindName";
        long expectedVersionNum = 0;
        MemoryKindFileRule expectedFile = new([MemoryEntryFileType.Pdf]);

        Assert.Equal(expectedID, model.ID);
        Assert.True(JsonElement.DeepEquals(expectedAttributesSchema, model.AttributesSchema));
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedKindName, model.KindName);
        Assert.Equal(expectedVersionNum, model.VersionNum);
        Assert.Equal(expectedFile, model.File);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MemoryKindVersion
        {
            ID = "id",
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            KindName = "kindName",
            VersionNum = 0,
            File = new([MemoryEntryFileType.Pdf]),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MemoryKindVersion>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MemoryKindVersion
        {
            ID = "id",
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            KindName = "kindName",
            VersionNum = 0,
            File = new([MemoryEntryFileType.Pdf]),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MemoryKindVersion>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        JsonElement expectedAttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}");
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedKindName = "kindName";
        long expectedVersionNum = 0;
        MemoryKindFileRule expectedFile = new([MemoryEntryFileType.Pdf]);

        Assert.Equal(expectedID, deserialized.ID);
        Assert.True(
            JsonElement.DeepEquals(expectedAttributesSchema, deserialized.AttributesSchema)
        );
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedKindName, deserialized.KindName);
        Assert.Equal(expectedVersionNum, deserialized.VersionNum);
        Assert.Equal(expectedFile, deserialized.File);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MemoryKindVersion
        {
            ID = "id",
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            KindName = "kindName",
            VersionNum = 0,
            File = new([MemoryEntryFileType.Pdf]),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MemoryKindVersion
        {
            ID = "id",
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            KindName = "kindName",
            VersionNum = 0,
        };

        Assert.Null(model.File);
        Assert.False(model.RawData.ContainsKey("file"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new MemoryKindVersion
        {
            ID = "id",
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            KindName = "kindName",
            VersionNum = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new MemoryKindVersion
        {
            ID = "id",
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            KindName = "kindName",
            VersionNum = 0,

            // Null should be interpreted as omitted for these properties
            File = null,
        };

        Assert.Null(model.File);
        Assert.False(model.RawData.ContainsKey("file"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MemoryKindVersion
        {
            ID = "id",
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            KindName = "kindName",
            VersionNum = 0,

            // Null should be interpreted as omitted for these properties
            File = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MemoryKindVersion
        {
            ID = "id",
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}"),
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            KindName = "kindName",
            VersionNum = 0,
            File = new([MemoryEntryFileType.Pdf]),
        };

        MemoryKindVersion copied = new(model);

        Assert.Equal(model, copied);
    }
}
