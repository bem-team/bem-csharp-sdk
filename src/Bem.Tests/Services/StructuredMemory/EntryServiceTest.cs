using System.Text.Json;
using System.Threading.Tasks;

namespace Bem.Tests.Services.StructuredMemory;

public class EntryServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Create_Works()
    {
        var memoryEntry = await this.client.StructuredMemory.Entries.Create(
            "bucketKey",
            new()
            {
                Attributes = JsonSerializer.Deserialize<JsonElement>(
                    """
                    {
                      "invoiceNumber": "INV-2041",
                      "totalAmount": 1250.5
                    }
                    """
                ),
                Key = "INV-2041",
                KindName = "invoice",
                KindVersionNum = 1,
            },
            TestContext.Current.CancellationToken
        );
        memoryEntry.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Retrieve_Works()
    {
        var memoryEntry = await this.client.StructuredMemory.Entries.Retrieve(
            "entryKey",
            new() { BucketKey = "bucketKey", KindName = "kindName" },
            TestContext.Current.CancellationToken
        );
        memoryEntry.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task List_Works()
    {
        var page = await this.client.StructuredMemory.Entries.List(
            "kindName",
            new() { BucketKey = "bucketKey" },
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Delete_Works()
    {
        await this.client.StructuredMemory.Entries.Delete(
            "entryKey",
            new() { BucketKey = "bucketKey", KindName = "kindName" },
            TestContext.Current.CancellationToken
        );
    }
}
