using System;
using System.Collections.Generic;
using System.Text.Json;
using Bem.Core;
using Bem.Models.StructuredMemory;
using Bem.Models.StructuredMemory.Entries;

namespace Bem.Tests.Models.StructuredMemory.Entries;

public class EntryListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new EntryListPageResponse
        {
            Entries =
            [
                new()
                {
                    ID = "id",
                    Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
                    BucketKey = "bucketKey",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
            TotalCount = 0,
        };

        List<MemoryEntry> expectedEntries =
        [
            new()
            {
                ID = "id",
                Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
                BucketKey = "bucketKey",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
        long expectedTotalCount = 0;

        Assert.Equal(expectedEntries.Count, model.Entries.Count);
        for (int i = 0; i < expectedEntries.Count; i++)
        {
            Assert.Equal(expectedEntries[i], model.Entries[i]);
        }
        Assert.Equal(expectedTotalCount, model.TotalCount);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new EntryListPageResponse
        {
            Entries =
            [
                new()
                {
                    ID = "id",
                    Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
                    BucketKey = "bucketKey",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
            TotalCount = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EntryListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new EntryListPageResponse
        {
            Entries =
            [
                new()
                {
                    ID = "id",
                    Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
                    BucketKey = "bucketKey",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
            TotalCount = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EntryListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<MemoryEntry> expectedEntries =
        [
            new()
            {
                ID = "id",
                Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
                BucketKey = "bucketKey",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
        long expectedTotalCount = 0;

        Assert.Equal(expectedEntries.Count, deserialized.Entries.Count);
        for (int i = 0; i < expectedEntries.Count; i++)
        {
            Assert.Equal(expectedEntries[i], deserialized.Entries[i]);
        }
        Assert.Equal(expectedTotalCount, deserialized.TotalCount);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new EntryListPageResponse
        {
            Entries =
            [
                new()
                {
                    ID = "id",
                    Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
                    BucketKey = "bucketKey",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
            TotalCount = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new EntryListPageResponse
        {
            Entries =
            [
                new()
                {
                    ID = "id",
                    Attributes = JsonSerializer.Deserialize<JsonElement>("{}"),
                    BucketKey = "bucketKey",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
            TotalCount = 0,
        };

        EntryListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
