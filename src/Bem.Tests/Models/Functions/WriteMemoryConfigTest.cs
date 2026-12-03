using System.Text.Json;
using Bem.Core;
using Bem.Models.Functions;

namespace Bem.Tests.Models.Functions;

public class WriteMemoryConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new WriteMemoryConfig { KindName = "kindName", KindVersionNum = 0 };

        string expectedKindName = "kindName";
        long expectedKindVersionNum = 0;

        Assert.Equal(expectedKindName, model.KindName);
        Assert.Equal(expectedKindVersionNum, model.KindVersionNum);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new WriteMemoryConfig { KindName = "kindName", KindVersionNum = 0 };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WriteMemoryConfig>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new WriteMemoryConfig { KindName = "kindName", KindVersionNum = 0 };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WriteMemoryConfig>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedKindName = "kindName";
        long expectedKindVersionNum = 0;

        Assert.Equal(expectedKindName, deserialized.KindName);
        Assert.Equal(expectedKindVersionNum, deserialized.KindVersionNum);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new WriteMemoryConfig { KindName = "kindName", KindVersionNum = 0 };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new WriteMemoryConfig { KindName = "kindName", KindVersionNum = 0 };

        WriteMemoryConfig copied = new(model);

        Assert.Equal(model, copied);
    }
}
