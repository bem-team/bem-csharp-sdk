using System.Threading.Tasks;

namespace Bem.Tests.Services.StructuredMemory;

public class BucketServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Create_Works()
    {
        var memoryBucket = await this.client.StructuredMemory.Buckets.Create(
            new() { Key = "supplier-1042" },
            TestContext.Current.CancellationToken
        );
        memoryBucket.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Retrieve_Works()
    {
        var memoryBucket = await this.client.StructuredMemory.Buckets.Retrieve(
            "bucketKey",
            new(),
            TestContext.Current.CancellationToken
        );
        memoryBucket.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task List_Works()
    {
        var page = await this.client.StructuredMemory.Buckets.List(
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Delete_Works()
    {
        await this.client.StructuredMemory.Buckets.Delete(
            "bucketKey",
            new(),
            TestContext.Current.CancellationToken
        );
    }
}
