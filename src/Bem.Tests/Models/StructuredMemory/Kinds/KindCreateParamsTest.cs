using System;
using System.Text.Json;
using Bem.Models.StructuredMemory;
using Bem.Models.StructuredMemory.Kinds;

namespace Bem.Tests.Models.StructuredMemory.Kinds;

public class KindCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new KindCreateParams
        {
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "object",
                  "properties": {
                    "invoiceNumber": {
                      "type": "string"
                    },
                    "totalAmount": {
                      "type": "number"
                    }
                  },
                  "required": [
                    "invoiceNumber",
                    "totalAmount"
                  ]
                }
                """
            ),
            Name = "invoice",
            File = new([MemoryEntryFileType.Pdf]),
        };

        JsonElement expectedAttributesSchema = JsonSerializer.Deserialize<JsonElement>(
            """
            {
              "type": "object",
              "properties": {
                "invoiceNumber": {
                  "type": "string"
                },
                "totalAmount": {
                  "type": "number"
                }
              },
              "required": [
                "invoiceNumber",
                "totalAmount"
              ]
            }
            """
        );
        string expectedName = "invoice";
        MemoryKindFileRule expectedFile = new([MemoryEntryFileType.Pdf]);

        Assert.True(JsonElement.DeepEquals(expectedAttributesSchema, parameters.AttributesSchema));
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedFile, parameters.File);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new KindCreateParams
        {
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "object",
                  "properties": {
                    "invoiceNumber": {
                      "type": "string"
                    },
                    "totalAmount": {
                      "type": "number"
                    }
                  },
                  "required": [
                    "invoiceNumber",
                    "totalAmount"
                  ]
                }
                """
            ),
            Name = "invoice",
        };

        Assert.Null(parameters.File);
        Assert.False(parameters.RawBodyData.ContainsKey("file"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new KindCreateParams
        {
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "object",
                  "properties": {
                    "invoiceNumber": {
                      "type": "string"
                    },
                    "totalAmount": {
                      "type": "number"
                    }
                  },
                  "required": [
                    "invoiceNumber",
                    "totalAmount"
                  ]
                }
                """
            ),
            Name = "invoice",

            // Null should be interpreted as omitted for these properties
            File = null,
        };

        Assert.Null(parameters.File);
        Assert.False(parameters.RawBodyData.ContainsKey("file"));
    }

    [Fact]
    public void Url_Works()
    {
        KindCreateParams parameters = new()
        {
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "object",
                  "properties": {
                    "invoiceNumber": {
                      "type": "string"
                    },
                    "totalAmount": {
                      "type": "number"
                    }
                  },
                  "required": [
                    "invoiceNumber",
                    "totalAmount"
                  ]
                }
                """
            ),
            Name = "invoice",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.bem.ai/v3/structured-memory/kinds"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new KindCreateParams
        {
            AttributesSchema = JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "object",
                  "properties": {
                    "invoiceNumber": {
                      "type": "string"
                    },
                    "totalAmount": {
                      "type": "number"
                    }
                  },
                  "required": [
                    "invoiceNumber",
                    "totalAmount"
                  ]
                }
                """
            ),
            Name = "invoice",
            File = new([MemoryEntryFileType.Pdf]),
        };

        KindCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
