using System;
using Bem.Models.StructuredMemory.Entries;

namespace Bem.Tests.Models.StructuredMemory.Entries;

public class EntryRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new EntryRetrieveParams
        {
            BucketKey = "bucketKey",
            KindName = "kindName",
            EntryKey = "entryKey",
        };

        string expectedBucketKey = "bucketKey";
        string expectedKindName = "kindName";
        string expectedEntryKey = "entryKey";

        Assert.Equal(expectedBucketKey, parameters.BucketKey);
        Assert.Equal(expectedKindName, parameters.KindName);
        Assert.Equal(expectedEntryKey, parameters.EntryKey);
    }

    [Fact]
    public void Url_Works()
    {
        EntryRetrieveParams parameters = new()
        {
            BucketKey = "bucketKey",
            KindName = "kindName",
            EntryKey = "entryKey",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.bem.ai/v3/structured-memory/buckets/bucketKey/kinds/kindName/entries/entryKey"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new EntryRetrieveParams
        {
            BucketKey = "bucketKey",
            KindName = "kindName",
            EntryKey = "entryKey",
        };

        EntryRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
