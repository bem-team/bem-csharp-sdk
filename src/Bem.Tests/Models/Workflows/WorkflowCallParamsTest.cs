using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Bem.Core;
using Bem.Models.Eval.Score;
using Bem.Models.Workflows;
using Outputs = Bem.Models.Outputs;

namespace Bem.Tests.Models.Workflows;

public class WorkflowCallParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new WorkflowCallParams
        {
            WorkflowName = "workflowName",
            Input = new()
            {
                BatchFiles = new()
                {
                    Inputs =
                    [
                        new()
                        {
                            InputContent = "inputContent",
                            InputType = Outputs::InputType.Csv,
                            ItemReferenceID = "itemReferenceID",
                            Tag = "tag",
                        },
                    ],
                },
                SingleFile = new()
                {
                    InputContent = "inputContent",
                    InputType = Outputs::InputType.Csv,
                },
            },
            Wait = true,
            Bucket = "bucket",
            CallReferenceID = "callReferenceID",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string expectedWorkflowName = "workflowName";
        Input expectedInput = new()
        {
            BatchFiles = new()
            {
                Inputs =
                [
                    new()
                    {
                        InputContent = "inputContent",
                        InputType = Outputs::InputType.Csv,
                        ItemReferenceID = "itemReferenceID",
                        Tag = "tag",
                    },
                ],
            },
            SingleFile = new()
            {
                InputContent = "inputContent",
                InputType = Outputs::InputType.Csv,
            },
        };
        bool expectedWait = true;
        string expectedBucket = "bucket";
        string expectedCallReferenceID = "callReferenceID";
        JsonElement expectedMetadata = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedWorkflowName, parameters.WorkflowName);
        Assert.Equal(expectedInput, parameters.Input);
        Assert.Equal(expectedWait, parameters.Wait);
        Assert.Equal(expectedBucket, parameters.Bucket);
        Assert.Equal(expectedCallReferenceID, parameters.CallReferenceID);
        Assert.NotNull(parameters.Metadata);
        Assert.True(JsonElement.DeepEquals(expectedMetadata, parameters.Metadata.Value));
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new WorkflowCallParams
        {
            WorkflowName = "workflowName",
            Input = new()
            {
                BatchFiles = new()
                {
                    Inputs =
                    [
                        new()
                        {
                            InputContent = "inputContent",
                            InputType = Outputs::InputType.Csv,
                            ItemReferenceID = "itemReferenceID",
                            Tag = "tag",
                        },
                    ],
                },
                SingleFile = new()
                {
                    InputContent = "inputContent",
                    InputType = Outputs::InputType.Csv,
                },
            },
        };

        Assert.Null(parameters.Wait);
        Assert.False(parameters.RawQueryData.ContainsKey("wait"));
        Assert.Null(parameters.Bucket);
        Assert.False(parameters.RawBodyData.ContainsKey("bucket"));
        Assert.Null(parameters.CallReferenceID);
        Assert.False(parameters.RawBodyData.ContainsKey("callReferenceID"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new WorkflowCallParams
        {
            WorkflowName = "workflowName",
            Input = new()
            {
                BatchFiles = new()
                {
                    Inputs =
                    [
                        new()
                        {
                            InputContent = "inputContent",
                            InputType = Outputs::InputType.Csv,
                            ItemReferenceID = "itemReferenceID",
                            Tag = "tag",
                        },
                    ],
                },
                SingleFile = new()
                {
                    InputContent = "inputContent",
                    InputType = Outputs::InputType.Csv,
                },
            },

            // Null should be interpreted as omitted for these properties
            Wait = null,
            Bucket = null,
            CallReferenceID = null,
            Metadata = null,
        };

        Assert.Null(parameters.Wait);
        Assert.False(parameters.RawQueryData.ContainsKey("wait"));
        Assert.Null(parameters.Bucket);
        Assert.False(parameters.RawBodyData.ContainsKey("bucket"));
        Assert.Null(parameters.CallReferenceID);
        Assert.False(parameters.RawBodyData.ContainsKey("callReferenceID"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
    }

    [Fact]
    public void Url_Works()
    {
        WorkflowCallParams parameters = new()
        {
            WorkflowName = "workflowName",
            Input = new()
            {
                BatchFiles = new()
                {
                    Inputs =
                    [
                        new()
                        {
                            InputContent = "inputContent",
                            InputType = Outputs::InputType.Csv,
                            ItemReferenceID = "itemReferenceID",
                            Tag = "tag",
                        },
                    ],
                },
                SingleFile = new()
                {
                    InputContent = "inputContent",
                    InputType = Outputs::InputType.Csv,
                },
            },
            Wait = true,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.bem.ai/v3/workflows/workflowName/call?wait=true"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new WorkflowCallParams
        {
            WorkflowName = "workflowName",
            Input = new()
            {
                BatchFiles = new()
                {
                    Inputs =
                    [
                        new()
                        {
                            InputContent = "inputContent",
                            InputType = Outputs::InputType.Csv,
                            ItemReferenceID = "itemReferenceID",
                            Tag = "tag",
                        },
                    ],
                },
                SingleFile = new()
                {
                    InputContent = "inputContent",
                    InputType = Outputs::InputType.Csv,
                },
            },
            Wait = true,
            Bucket = "bucket",
            CallReferenceID = "callReferenceID",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        WorkflowCallParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }

    [Fact]
    public async Task BodyContent_SendsApplicationJson()
    {
        var parameters = new WorkflowCallParams
        {
            WorkflowName = "workflowName",
            Input = new()
            {
                SingleFile = new()
                {
                    InputContent = "inputContent",
                    InputType = Outputs::InputType.Csv,
                },
            },
            Bucket = "bucket",
        };

        var body = parameters.BodyContent();

        Assert.NotNull(body);
        Assert.Equal("application/json", body.Headers.ContentType?.MediaType);

        var json = await body.ReadAsStringAsync(
#if NET
            TestContext.Current.CancellationToken
#endif
        );
        using var parsed = JsonDocument.Parse(json);
        Assert.Equal(
            "inputContent",
            parsed
                .RootElement.GetProperty("input")
                .GetProperty("singleFile")
                .GetProperty("inputContent")
                .GetString()
        );
        Assert.Equal("bucket", parsed.RootElement.GetProperty("bucket").GetString());
    }
}

public class InputTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Input
        {
            BatchFiles = new()
            {
                Inputs =
                [
                    new()
                    {
                        InputContent = "inputContent",
                        InputType = Outputs::InputType.Csv,
                        ItemReferenceID = "itemReferenceID",
                        Tag = "tag",
                    },
                ],
            },
            SingleFile = new()
            {
                InputContent = "inputContent",
                InputType = Outputs::InputType.Csv,
            },
        };

        BatchFiles expectedBatchFiles = new()
        {
            Inputs =
            [
                new()
                {
                    InputContent = "inputContent",
                    InputType = Outputs::InputType.Csv,
                    ItemReferenceID = "itemReferenceID",
                    Tag = "tag",
                },
            ],
        };
        FileInput expectedSingleFile = new()
        {
            InputContent = "inputContent",
            InputType = Outputs::InputType.Csv,
        };

        Assert.Equal(expectedBatchFiles, model.BatchFiles);
        Assert.Equal(expectedSingleFile, model.SingleFile);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Input
        {
            BatchFiles = new()
            {
                Inputs =
                [
                    new()
                    {
                        InputContent = "inputContent",
                        InputType = Outputs::InputType.Csv,
                        ItemReferenceID = "itemReferenceID",
                        Tag = "tag",
                    },
                ],
            },
            SingleFile = new()
            {
                InputContent = "inputContent",
                InputType = Outputs::InputType.Csv,
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Input>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Input
        {
            BatchFiles = new()
            {
                Inputs =
                [
                    new()
                    {
                        InputContent = "inputContent",
                        InputType = Outputs::InputType.Csv,
                        ItemReferenceID = "itemReferenceID",
                        Tag = "tag",
                    },
                ],
            },
            SingleFile = new()
            {
                InputContent = "inputContent",
                InputType = Outputs::InputType.Csv,
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Input>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        BatchFiles expectedBatchFiles = new()
        {
            Inputs =
            [
                new()
                {
                    InputContent = "inputContent",
                    InputType = Outputs::InputType.Csv,
                    ItemReferenceID = "itemReferenceID",
                    Tag = "tag",
                },
            ],
        };
        FileInput expectedSingleFile = new()
        {
            InputContent = "inputContent",
            InputType = Outputs::InputType.Csv,
        };

        Assert.Equal(expectedBatchFiles, deserialized.BatchFiles);
        Assert.Equal(expectedSingleFile, deserialized.SingleFile);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Input
        {
            BatchFiles = new()
            {
                Inputs =
                [
                    new()
                    {
                        InputContent = "inputContent",
                        InputType = Outputs::InputType.Csv,
                        ItemReferenceID = "itemReferenceID",
                        Tag = "tag",
                    },
                ],
            },
            SingleFile = new()
            {
                InputContent = "inputContent",
                InputType = Outputs::InputType.Csv,
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Input { };

        Assert.Null(model.BatchFiles);
        Assert.False(model.RawData.ContainsKey("batchFiles"));
        Assert.Null(model.SingleFile);
        Assert.False(model.RawData.ContainsKey("singleFile"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Input { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Input
        {
            // Null should be interpreted as omitted for these properties
            BatchFiles = null,
            SingleFile = null,
        };

        Assert.Null(model.BatchFiles);
        Assert.False(model.RawData.ContainsKey("batchFiles"));
        Assert.Null(model.SingleFile);
        Assert.False(model.RawData.ContainsKey("singleFile"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Input
        {
            // Null should be interpreted as omitted for these properties
            BatchFiles = null,
            SingleFile = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Input
        {
            BatchFiles = new()
            {
                Inputs =
                [
                    new()
                    {
                        InputContent = "inputContent",
                        InputType = Outputs::InputType.Csv,
                        ItemReferenceID = "itemReferenceID",
                        Tag = "tag",
                    },
                ],
            },
            SingleFile = new()
            {
                InputContent = "inputContent",
                InputType = Outputs::InputType.Csv,
            },
        };

        Input copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BatchFilesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BatchFiles
        {
            Inputs =
            [
                new()
                {
                    InputContent = "inputContent",
                    InputType = Outputs::InputType.Csv,
                    ItemReferenceID = "itemReferenceID",
                    Tag = "tag",
                },
            ],
        };

        List<BatchFilesInput> expectedInputs =
        [
            new()
            {
                InputContent = "inputContent",
                InputType = Outputs::InputType.Csv,
                ItemReferenceID = "itemReferenceID",
                Tag = "tag",
            },
        ];

        Assert.NotNull(model.Inputs);
        Assert.Equal(expectedInputs.Count, model.Inputs.Count);
        for (int i = 0; i < expectedInputs.Count; i++)
        {
            Assert.Equal(expectedInputs[i], model.Inputs[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BatchFiles
        {
            Inputs =
            [
                new()
                {
                    InputContent = "inputContent",
                    InputType = Outputs::InputType.Csv,
                    ItemReferenceID = "itemReferenceID",
                    Tag = "tag",
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BatchFiles>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BatchFiles
        {
            Inputs =
            [
                new()
                {
                    InputContent = "inputContent",
                    InputType = Outputs::InputType.Csv,
                    ItemReferenceID = "itemReferenceID",
                    Tag = "tag",
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BatchFiles>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BatchFilesInput> expectedInputs =
        [
            new()
            {
                InputContent = "inputContent",
                InputType = Outputs::InputType.Csv,
                ItemReferenceID = "itemReferenceID",
                Tag = "tag",
            },
        ];

        Assert.NotNull(deserialized.Inputs);
        Assert.Equal(expectedInputs.Count, deserialized.Inputs.Count);
        for (int i = 0; i < expectedInputs.Count; i++)
        {
            Assert.Equal(expectedInputs[i], deserialized.Inputs[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BatchFiles
        {
            Inputs =
            [
                new()
                {
                    InputContent = "inputContent",
                    InputType = Outputs::InputType.Csv,
                    ItemReferenceID = "itemReferenceID",
                    Tag = "tag",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BatchFiles { };

        Assert.Null(model.Inputs);
        Assert.False(model.RawData.ContainsKey("inputs"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BatchFiles { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BatchFiles
        {
            // Null should be interpreted as omitted for these properties
            Inputs = null,
        };

        Assert.Null(model.Inputs);
        Assert.False(model.RawData.ContainsKey("inputs"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BatchFiles
        {
            // Null should be interpreted as omitted for these properties
            Inputs = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BatchFiles
        {
            Inputs =
            [
                new()
                {
                    InputContent = "inputContent",
                    InputType = Outputs::InputType.Csv,
                    ItemReferenceID = "itemReferenceID",
                    Tag = "tag",
                },
            ],
        };

        BatchFiles copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BatchFilesInputTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BatchFilesInput
        {
            InputContent = "inputContent",
            InputType = Outputs::InputType.Csv,
            ItemReferenceID = "itemReferenceID",
            Tag = "tag",
        };

        string expectedInputContent = "inputContent";
        ApiEnum<string, Outputs::InputType> expectedInputType = Outputs::InputType.Csv;
        string expectedItemReferenceID = "itemReferenceID";
        string expectedTag = "tag";

        Assert.Equal(expectedInputContent, model.InputContent);
        Assert.Equal(expectedInputType, model.InputType);
        Assert.Equal(expectedItemReferenceID, model.ItemReferenceID);
        Assert.Equal(expectedTag, model.Tag);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BatchFilesInput
        {
            InputContent = "inputContent",
            InputType = Outputs::InputType.Csv,
            ItemReferenceID = "itemReferenceID",
            Tag = "tag",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BatchFilesInput>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BatchFilesInput
        {
            InputContent = "inputContent",
            InputType = Outputs::InputType.Csv,
            ItemReferenceID = "itemReferenceID",
            Tag = "tag",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BatchFilesInput>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedInputContent = "inputContent";
        ApiEnum<string, Outputs::InputType> expectedInputType = Outputs::InputType.Csv;
        string expectedItemReferenceID = "itemReferenceID";
        string expectedTag = "tag";

        Assert.Equal(expectedInputContent, deserialized.InputContent);
        Assert.Equal(expectedInputType, deserialized.InputType);
        Assert.Equal(expectedItemReferenceID, deserialized.ItemReferenceID);
        Assert.Equal(expectedTag, deserialized.Tag);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BatchFilesInput
        {
            InputContent = "inputContent",
            InputType = Outputs::InputType.Csv,
            ItemReferenceID = "itemReferenceID",
            Tag = "tag",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BatchFilesInput
        {
            InputContent = "inputContent",
            InputType = Outputs::InputType.Csv,
        };

        Assert.Null(model.ItemReferenceID);
        Assert.False(model.RawData.ContainsKey("itemReferenceID"));
        Assert.Null(model.Tag);
        Assert.False(model.RawData.ContainsKey("tag"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BatchFilesInput
        {
            InputContent = "inputContent",
            InputType = Outputs::InputType.Csv,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BatchFilesInput
        {
            InputContent = "inputContent",
            InputType = Outputs::InputType.Csv,

            // Null should be interpreted as omitted for these properties
            ItemReferenceID = null,
            Tag = null,
        };

        Assert.Null(model.ItemReferenceID);
        Assert.False(model.RawData.ContainsKey("itemReferenceID"));
        Assert.Null(model.Tag);
        Assert.False(model.RawData.ContainsKey("tag"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BatchFilesInput
        {
            InputContent = "inputContent",
            InputType = Outputs::InputType.Csv,

            // Null should be interpreted as omitted for these properties
            ItemReferenceID = null,
            Tag = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BatchFilesInput
        {
            InputContent = "inputContent",
            InputType = Outputs::InputType.Csv,
            ItemReferenceID = "itemReferenceID",
            Tag = "tag",
        };

        BatchFilesInput copied = new(model);

        Assert.Equal(model, copied);
    }
}
