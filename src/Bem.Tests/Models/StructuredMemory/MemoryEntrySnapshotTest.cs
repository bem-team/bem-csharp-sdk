using System.Text.Json;
using Bem.Core;
using Bem.Models.StructuredMemory;

namespace Bem.Tests.Models.StructuredMemory;

public class MemoryEntrySnapshotTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MemoryEntrySnapshot
        {
            ID = "id",
            Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
            BucketKey = "bucketKey",
            Key = "key",
            KindName = "kindName",
            KindVersionNum = 0,
            File = new()
            {
                InputType = MemoryEntryFileType.Pdf,
                DownloadUrl = "https://example.com",
                Name = "name",
            },
            ProducingCallID = "producingCallID",
        };

        string expectedID = "id";
        JsonElement expectedAttributes = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedBucketKey = "bucketKey";
        string expectedKey = "key";
        string expectedKindName = "kindName";
        long expectedKindVersionNum = 0;
        MemoryEntryFile expectedFile = new()
        {
            InputType = MemoryEntryFileType.Pdf,
            DownloadUrl = "https://example.com",
            Name = "name",
        };
        string expectedProducingCallID = "producingCallID";

        Assert.Equal(expectedID, model.ID);
        Assert.True(JsonElement.DeepEquals(expectedAttributes, model.Attributes));
        Assert.Equal(expectedBucketKey, model.BucketKey);
        Assert.Equal(expectedKey, model.Key);
        Assert.Equal(expectedKindName, model.KindName);
        Assert.Equal(expectedKindVersionNum, model.KindVersionNum);
        Assert.Equal(expectedFile, model.File);
        Assert.Equal(expectedProducingCallID, model.ProducingCallID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MemoryEntrySnapshot
        {
            ID = "id",
            Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
            BucketKey = "bucketKey",
            Key = "key",
            KindName = "kindName",
            KindVersionNum = 0,
            File = new()
            {
                InputType = MemoryEntryFileType.Pdf,
                DownloadUrl = "https://example.com",
                Name = "name",
            },
            ProducingCallID = "producingCallID",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MemoryEntrySnapshot>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MemoryEntrySnapshot
        {
            ID = "id",
            Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
            BucketKey = "bucketKey",
            Key = "key",
            KindName = "kindName",
            KindVersionNum = 0,
            File = new()
            {
                InputType = MemoryEntryFileType.Pdf,
                DownloadUrl = "https://example.com",
                Name = "name",
            },
            ProducingCallID = "producingCallID",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MemoryEntrySnapshot>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        JsonElement expectedAttributes = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedBucketKey = "bucketKey";
        string expectedKey = "key";
        string expectedKindName = "kindName";
        long expectedKindVersionNum = 0;
        MemoryEntryFile expectedFile = new()
        {
            InputType = MemoryEntryFileType.Pdf,
            DownloadUrl = "https://example.com",
            Name = "name",
        };
        string expectedProducingCallID = "producingCallID";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.True(JsonElement.DeepEquals(expectedAttributes, deserialized.Attributes));
        Assert.Equal(expectedBucketKey, deserialized.BucketKey);
        Assert.Equal(expectedKey, deserialized.Key);
        Assert.Equal(expectedKindName, deserialized.KindName);
        Assert.Equal(expectedKindVersionNum, deserialized.KindVersionNum);
        Assert.Equal(expectedFile, deserialized.File);
        Assert.Equal(expectedProducingCallID, deserialized.ProducingCallID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MemoryEntrySnapshot
        {
            ID = "id",
            Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
            BucketKey = "bucketKey",
            Key = "key",
            KindName = "kindName",
            KindVersionNum = 0,
            File = new()
            {
                InputType = MemoryEntryFileType.Pdf,
                DownloadUrl = "https://example.com",
                Name = "name",
            },
            ProducingCallID = "producingCallID",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MemoryEntrySnapshot
        {
            ID = "id",
            Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
            BucketKey = "bucketKey",
            Key = "key",
            KindName = "kindName",
            KindVersionNum = 0,
        };

        Assert.Null(model.File);
        Assert.False(model.RawData.ContainsKey("file"));
        Assert.Null(model.ProducingCallID);
        Assert.False(model.RawData.ContainsKey("producingCallID"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new MemoryEntrySnapshot
        {
            ID = "id",
            Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
            BucketKey = "bucketKey",
            Key = "key",
            KindName = "kindName",
            KindVersionNum = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new MemoryEntrySnapshot
        {
            ID = "id",
            Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
            BucketKey = "bucketKey",
            Key = "key",
            KindName = "kindName",
            KindVersionNum = 0,

            // Null should be interpreted as omitted for these properties
            File = null,
            ProducingCallID = null,
        };

        Assert.Null(model.File);
        Assert.False(model.RawData.ContainsKey("file"));
        Assert.Null(model.ProducingCallID);
        Assert.False(model.RawData.ContainsKey("producingCallID"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MemoryEntrySnapshot
        {
            ID = "id",
            Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
            BucketKey = "bucketKey",
            Key = "key",
            KindName = "kindName",
            KindVersionNum = 0,

            // Null should be interpreted as omitted for these properties
            File = null,
            ProducingCallID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MemoryEntrySnapshot
        {
            ID = "id",
            Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
            BucketKey = "bucketKey",
            Key = "key",
            KindName = "kindName",
            KindVersionNum = 0,
            File = new()
            {
                InputType = MemoryEntryFileType.Pdf,
                DownloadUrl = "https://example.com",
                Name = "name",
            },
            ProducingCallID = "producingCallID",
        };

        MemoryEntrySnapshot copied = new(model);

        Assert.Equal(model, copied);
    }
}
