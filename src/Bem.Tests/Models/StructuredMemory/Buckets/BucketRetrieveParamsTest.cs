using System;
using Bem.Models.StructuredMemory.Buckets;

namespace Bem.Tests.Models.StructuredMemory.Buckets;

public class BucketRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BucketRetrieveParams { BucketKey = "bucketKey" };

        string expectedBucketKey = "bucketKey";

        Assert.Equal(expectedBucketKey, parameters.BucketKey);
    }

    [Fact]
    public void Url_Works()
    {
        BucketRetrieveParams parameters = new() { BucketKey = "bucketKey" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.bem.ai/v3/structured-memory/buckets/bucketKey"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new BucketRetrieveParams { BucketKey = "bucketKey" };

        BucketRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
