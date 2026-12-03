using System;
using Bem.Models.StructuredMemory.Kinds.Versions;

namespace Bem.Tests.Models.StructuredMemory.Kinds.Versions;

public class VersionRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new VersionRetrieveParams { KindName = "kindName", VersionNum = 0 };

        string expectedKindName = "kindName";
        long expectedVersionNum = 0;

        Assert.Equal(expectedKindName, parameters.KindName);
        Assert.Equal(expectedVersionNum, parameters.VersionNum);
    }

    [Fact]
    public void Url_Works()
    {
        VersionRetrieveParams parameters = new() { KindName = "kindName", VersionNum = 0 };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.bem.ai/v3/structured-memory/kinds/kindName/versions/0"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new VersionRetrieveParams { KindName = "kindName", VersionNum = 0 };

        VersionRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
