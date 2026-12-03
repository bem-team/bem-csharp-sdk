using System.Text.Json;
using System.Threading.Tasks;

namespace Bem.Tests.Services.StructuredMemory;

public class KindServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Create_Works()
    {
        var memoryKind = await this.client.StructuredMemory.Kinds.Create(
            new()
            {
                AttributesSchema = JsonSerializer.Deserialize<JsonElement>(
                    """
                    {
                      "type": "object",
                      "properties": {
                        "invoiceNumber": {
                          "type": "string"
                        },
                        "totalAmount": {
                          "type": "number"
                        }
                      },
                      "required": [
                        "invoiceNumber",
                        "totalAmount"
                      ]
                    }
                    """
                ),
                Name = "invoice",
            },
            TestContext.Current.CancellationToken
        );
        memoryKind.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task List_Works()
    {
        var page = await this.client.StructuredMemory.Kinds.List(
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }
}
