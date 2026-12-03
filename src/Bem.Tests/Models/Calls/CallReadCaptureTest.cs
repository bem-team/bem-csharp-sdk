using System.Collections.Generic;
using System.Text.Json;
using Bem.Core;
using Bem.Models.Calls;
using Bem.Models.StructuredMemory;

namespace Bem.Tests.Models.Calls;

public class CallReadCaptureTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CallReadCapture
        {
            Entries =
            [
                new()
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
                },
            ],
            Selectors = ["string"],
        };

        List<MemoryEntrySnapshot> expectedEntries =
        [
            new()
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
            },
        ];
        List<string> expectedSelectors = ["string"];

        Assert.Equal(expectedEntries.Count, model.Entries.Count);
        for (int i = 0; i < expectedEntries.Count; i++)
        {
            Assert.Equal(expectedEntries[i], model.Entries[i]);
        }
        Assert.Equal(expectedSelectors.Count, model.Selectors.Count);
        for (int i = 0; i < expectedSelectors.Count; i++)
        {
            Assert.Equal(expectedSelectors[i], model.Selectors[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CallReadCapture
        {
            Entries =
            [
                new()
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
                },
            ],
            Selectors = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CallReadCapture>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CallReadCapture
        {
            Entries =
            [
                new()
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
                },
            ],
            Selectors = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CallReadCapture>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<MemoryEntrySnapshot> expectedEntries =
        [
            new()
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
            },
        ];
        List<string> expectedSelectors = ["string"];

        Assert.Equal(expectedEntries.Count, deserialized.Entries.Count);
        for (int i = 0; i < expectedEntries.Count; i++)
        {
            Assert.Equal(expectedEntries[i], deserialized.Entries[i]);
        }
        Assert.Equal(expectedSelectors.Count, deserialized.Selectors.Count);
        for (int i = 0; i < expectedSelectors.Count; i++)
        {
            Assert.Equal(expectedSelectors[i], deserialized.Selectors[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CallReadCapture
        {
            Entries =
            [
                new()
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
                },
            ],
            Selectors = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CallReadCapture
        {
            Entries =
            [
                new()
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
                },
            ],
            Selectors = ["string"],
        };

        CallReadCapture copied = new(model);

        Assert.Equal(model, copied);
    }
}
