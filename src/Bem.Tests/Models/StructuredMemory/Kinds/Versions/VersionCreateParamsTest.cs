using System;
using System.Text.Json;
using Bem.Models.StructuredMemory;
using Bem.Models.StructuredMemory.Kinds;
using Bem.Models.StructuredMemory.Kinds.Versions;

namespace Bem.Tests.Models.StructuredMemory.Kinds.Versions;

public class VersionCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new VersionCreateParams
        {
            KindName = "kindName",
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}"),
            File = new([MemoryEntryFileType.Pdf]),
        };

        string expectedKindName = "kindName";
        JsonElement expectedAttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}");
        MemoryKindFileRule expectedFile = new([MemoryEntryFileType.Pdf]);

        Assert.Equal(expectedKindName, parameters.KindName);
        Assert.True(JsonElement.DeepEquals(expectedAttributesSchema, parameters.AttributesSchema));
        Assert.Equal(expectedFile, parameters.File);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new VersionCreateParams
        {
            KindName = "kindName",
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Null(parameters.File);
        Assert.False(parameters.RawBodyData.ContainsKey("file"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new VersionCreateParams
        {
            KindName = "kindName",
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}"),

            // Null should be interpreted as omitted for these properties
            File = null,
        };

        Assert.Null(parameters.File);
        Assert.False(parameters.RawBodyData.ContainsKey("file"));
    }

    [Fact]
    public void Url_Works()
    {
        VersionCreateParams parameters = new()
        {
            KindName = "kindName",
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.bem.ai/v3/structured-memory/kinds/kindName/versions"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new VersionCreateParams
        {
            KindName = "kindName",
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}"),
            File = new([MemoryEntryFileType.Pdf]),
        };

        VersionCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
