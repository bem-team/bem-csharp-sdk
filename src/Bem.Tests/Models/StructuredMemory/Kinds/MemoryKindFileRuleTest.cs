using System.Collections.Generic;
using System.Text.Json;
using Bem.Core;
using Bem.Models.StructuredMemory;
using Bem.Models.StructuredMemory.Kinds;

namespace Bem.Tests.Models.StructuredMemory.Kinds;

public class MemoryKindFileRuleTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MemoryKindFileRule { InputTypes = [MemoryEntryFileType.Pdf] };

        List<ApiEnum<string, MemoryEntryFileType>> expectedInputTypes = [MemoryEntryFileType.Pdf];

        Assert.Equal(expectedInputTypes.Count, model.InputTypes.Count);
        for (int i = 0; i < expectedInputTypes.Count; i++)
        {
            Assert.Equal(expectedInputTypes[i], model.InputTypes[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MemoryKindFileRule { InputTypes = [MemoryEntryFileType.Pdf] };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MemoryKindFileRule>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MemoryKindFileRule { InputTypes = [MemoryEntryFileType.Pdf] };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MemoryKindFileRule>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<ApiEnum<string, MemoryEntryFileType>> expectedInputTypes = [MemoryEntryFileType.Pdf];

        Assert.Equal(expectedInputTypes.Count, deserialized.InputTypes.Count);
        for (int i = 0; i < expectedInputTypes.Count; i++)
        {
            Assert.Equal(expectedInputTypes[i], deserialized.InputTypes[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MemoryKindFileRule { InputTypes = [MemoryEntryFileType.Pdf] };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MemoryKindFileRule { InputTypes = [MemoryEntryFileType.Pdf] };

        MemoryKindFileRule copied = new(model);

        Assert.Equal(model, copied);
    }
}
