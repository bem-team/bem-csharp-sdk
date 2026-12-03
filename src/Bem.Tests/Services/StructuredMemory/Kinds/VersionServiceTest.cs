using System.Text.Json;
using System.Threading.Tasks;

namespace Bem.Tests.Services.StructuredMemory.Kinds;

public class VersionServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Create_Works()
    {
        var memoryKindVersion = await this.client.StructuredMemory.Kinds.Versions.Create(
            "kindName",
            new() { AttributesSchema = JsonSerializer.Deserialize<JsonElement>("{}") },
            TestContext.Current.CancellationToken
        );
        memoryKindVersion.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Retrieve_Works()
    {
        var memoryKindVersion = await this.client.StructuredMemory.Kinds.Versions.Retrieve(
            0,
            new() { KindName = "kindName" },
            TestContext.Current.CancellationToken
        );
        memoryKindVersion.Validate();
    }
}
