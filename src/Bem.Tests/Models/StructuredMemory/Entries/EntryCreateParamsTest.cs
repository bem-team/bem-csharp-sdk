using System;
using System.Text.Json;
using Bem.Core;
using Bem.Models.StructuredMemory;
using Bem.Models.StructuredMemory.Entries;

namespace Bem.Tests.Models.StructuredMemory.Entries;

public class EntryCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new EntryCreateParams
        {
            BucketKey = "bucketKey",
            Attributes = JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "invoiceNumber": "INV-2041",
                  "totalAmount": 1250.5
                }
                """
            ),
            Key = "INV-2041",
            KindName = "invoice",
            KindVersionNum = 1,
            File = new()
            {
                InputContent = "inputContent",
                InputType = MemoryEntryFileType.Pdf,
                Name = "name",
            },
        };

        string expectedBucketKey = "bucketKey";
        JsonElement expectedAttributes = JsonSerializer.Deserialize<JsonElement>(
            """
            {
              "invoiceNumber": "INV-2041",
              "totalAmount": 1250.5
            }
            """
        );
        string expectedKey = "INV-2041";
        string expectedKindName = "invoice";
        long expectedKindVersionNum = 1;
        File expectedFile = new()
        {
            InputContent = "inputContent",
            InputType = MemoryEntryFileType.Pdf,
            Name = "name",
        };

        Assert.Equal(expectedBucketKey, parameters.BucketKey);
        Assert.True(JsonElement.DeepEquals(expectedAttributes, parameters.Attributes));
        Assert.Equal(expectedKey, parameters.Key);
        Assert.Equal(expectedKindName, parameters.KindName);
        Assert.Equal(expectedKindVersionNum, parameters.KindVersionNum);
        Assert.Equal(expectedFile, parameters.File);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new EntryCreateParams
        {
            BucketKey = "bucketKey",
            Attributes = JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "invoiceNumber": "INV-2041",
                  "totalAmount": 1250.5
                }
                """
            ),
            Key = "INV-2041",
            KindName = "invoice",
            KindVersionNum = 1,
        };

        Assert.Null(parameters.File);
        Assert.False(parameters.RawBodyData.ContainsKey("file"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new EntryCreateParams
        {
            BucketKey = "bucketKey",
            Attributes = JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "invoiceNumber": "INV-2041",
                  "totalAmount": 1250.5
                }
                """
            ),
            Key = "INV-2041",
            KindName = "invoice",
            KindVersionNum = 1,

            // Null should be interpreted as omitted for these properties
            File = null,
        };

        Assert.Null(parameters.File);
        Assert.False(parameters.RawBodyData.ContainsKey("file"));
    }

    [Fact]
    public void Url_Works()
    {
        EntryCreateParams parameters = new()
        {
            BucketKey = "bucketKey",
            Attributes = JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "invoiceNumber": "INV-2041",
                  "totalAmount": 1250.5
                }
                """
            ),
            Key = "INV-2041",
            KindName = "invoice",
            KindVersionNum = 1,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.bem.ai/v3/structured-memory/buckets/bucketKey/entries"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new EntryCreateParams
        {
            BucketKey = "bucketKey",
            Attributes = JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "invoiceNumber": "INV-2041",
                  "totalAmount": 1250.5
                }
                """
            ),
            Key = "INV-2041",
            KindName = "invoice",
            KindVersionNum = 1,
            File = new()
            {
                InputContent = "inputContent",
                InputType = MemoryEntryFileType.Pdf,
                Name = "name",
            },
        };

        EntryCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class FileTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new File
        {
            InputContent = "inputContent",
            InputType = MemoryEntryFileType.Pdf,
            Name = "name",
        };

        string expectedInputContent = "inputContent";
        ApiEnum<string, MemoryEntryFileType> expectedInputType = MemoryEntryFileType.Pdf;
        string expectedName = "name";

        Assert.Equal(expectedInputContent, model.InputContent);
        Assert.Equal(expectedInputType, model.InputType);
        Assert.Equal(expectedName, model.Name);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new File
        {
            InputContent = "inputContent",
            InputType = MemoryEntryFileType.Pdf,
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<File>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new File
        {
            InputContent = "inputContent",
            InputType = MemoryEntryFileType.Pdf,
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<File>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedInputContent = "inputContent";
        ApiEnum<string, MemoryEntryFileType> expectedInputType = MemoryEntryFileType.Pdf;
        string expectedName = "name";

        Assert.Equal(expectedInputContent, deserialized.InputContent);
        Assert.Equal(expectedInputType, deserialized.InputType);
        Assert.Equal(expectedName, deserialized.Name);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new File
        {
            InputContent = "inputContent",
            InputType = MemoryEntryFileType.Pdf,
            Name = "name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new File { InputContent = "inputContent", InputType = MemoryEntryFileType.Pdf };

        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new File { InputContent = "inputContent", InputType = MemoryEntryFileType.Pdf };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new File
        {
            InputContent = "inputContent",
            InputType = MemoryEntryFileType.Pdf,

            // Null should be interpreted as omitted for these properties
            Name = null,
        };

        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new File
        {
            InputContent = "inputContent",
            InputType = MemoryEntryFileType.Pdf,

            // Null should be interpreted as omitted for these properties
            Name = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new File
        {
            InputContent = "inputContent",
            InputType = MemoryEntryFileType.Pdf,
            Name = "name",
        };

        File copied = new(model);

        Assert.Equal(model, copied);
    }
}
