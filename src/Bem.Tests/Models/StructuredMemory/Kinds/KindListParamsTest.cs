using System;
using Bem.Models.StructuredMemory.Kinds;

namespace Bem.Tests.Models.StructuredMemory.Kinds;

public class KindListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new KindListParams { Limit = 0, StartingAfter = "startingAfter" };

        int expectedLimit = 0;
        string expectedStartingAfter = "startingAfter";

        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedStartingAfter, parameters.StartingAfter);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new KindListParams { };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.StartingAfter);
        Assert.False(parameters.RawQueryData.ContainsKey("startingAfter"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new KindListParams
        {
            // Null should be interpreted as omitted for these properties
            Limit = null,
            StartingAfter = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.StartingAfter);
        Assert.False(parameters.RawQueryData.ContainsKey("startingAfter"));
    }

    [Fact]
    public void Url_Works()
    {
        KindListParams parameters = new() { Limit = 0, StartingAfter = "startingAfter" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.bem.ai/v3/structured-memory/kinds?limit=0&startingAfter=startingAfter"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new KindListParams { Limit = 0, StartingAfter = "startingAfter" };

        KindListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
