using System;
using Bem.Models.StructuredMemory.Buckets;

namespace Bem.Tests.Models.StructuredMemory.Buckets;

public class BucketCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BucketCreateParams
        {
            Key = "supplier-1042",
            DisplayName = "Supplier 1042",
        };

        string expectedKey = "supplier-1042";
        string expectedDisplayName = "Supplier 1042";

        Assert.Equal(expectedKey, parameters.Key);
        Assert.Equal(expectedDisplayName, parameters.DisplayName);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new BucketCreateParams { Key = "supplier-1042" };

        Assert.Null(parameters.DisplayName);
        Assert.False(parameters.RawBodyData.ContainsKey("displayName"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new BucketCreateParams
        {
            Key = "supplier-1042",

            // Null should be interpreted as omitted for these properties
            DisplayName = null,
        };

        Assert.Null(parameters.DisplayName);
        Assert.False(parameters.RawBodyData.ContainsKey("displayName"));
    }

    [Fact]
    public void Url_Works()
    {
        BucketCreateParams parameters = new() { Key = "supplier-1042" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.bem.ai/v3/structured-memory/buckets"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new BucketCreateParams
        {
            Key = "supplier-1042",
            DisplayName = "Supplier 1042",
        };

        BucketCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
