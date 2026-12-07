using System;
using Bem.Models.StructuredMemory.Entries;

namespace Bem.Tests.Models.StructuredMemory.Entries;

public class EntryListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new EntryListParams
        {
            BucketKey = "bucketKey",
            KindName = "kindName",
            EndingBefore = "endingBefore",
            Limit = 0,
            StartingAfter = "startingAfter",
        };

        string expectedBucketKey = "bucketKey";
        string expectedKindName = "kindName";
        string expectedEndingBefore = "endingBefore";
        int expectedLimit = 0;
        string expectedStartingAfter = "startingAfter";

        Assert.Equal(expectedBucketKey, parameters.BucketKey);
        Assert.Equal(expectedKindName, parameters.KindName);
        Assert.Equal(expectedEndingBefore, parameters.EndingBefore);
        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedStartingAfter, parameters.StartingAfter);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new EntryListParams { BucketKey = "bucketKey", KindName = "kindName" };

        Assert.Null(parameters.EndingBefore);
        Assert.False(parameters.RawQueryData.ContainsKey("endingBefore"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.StartingAfter);
        Assert.False(parameters.RawQueryData.ContainsKey("startingAfter"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new EntryListParams
        {
            BucketKey = "bucketKey",
            KindName = "kindName",

            // Null should be interpreted as omitted for these properties
            EndingBefore = null,
            Limit = null,
            StartingAfter = null,
        };

        Assert.Null(parameters.EndingBefore);
        Assert.False(parameters.RawQueryData.ContainsKey("endingBefore"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.StartingAfter);
        Assert.False(parameters.RawQueryData.ContainsKey("startingAfter"));
    }

    [Fact]
    public void Url_Works()
    {
        EntryListParams parameters = new()
        {
            BucketKey = "bucketKey",
            KindName = "kindName",
            EndingBefore = "endingBefore",
            Limit = 0,
            StartingAfter = "startingAfter",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.bem.ai/v3/structured-memory/buckets/bucketKey/kinds/kindName/entries?endingBefore=endingBefore&limit=0&startingAfter=startingAfter"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new EntryListParams
        {
            BucketKey = "bucketKey",
            KindName = "kindName",
            EndingBefore = "endingBefore",
            Limit = 0,
            StartingAfter = "startingAfter",
        };

        EntryListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
