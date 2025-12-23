namespace AzureIntegrationTool.Infrastructure.Configuration;

public class AzureServiceOptions
{
    public const string SectionName = "AzureServices";

    public AzureStorageOptions Storage { get; set; } = new();
    
    // Future service configurations:
    // public AzureServiceBusOptions ServiceBus { get; set; } = new();
    // public AzureCosmosDbOptions CosmosDb { get; set; } = new();
    // public AzureKeyVaultOptions KeyVault { get; set; } = new();
}
