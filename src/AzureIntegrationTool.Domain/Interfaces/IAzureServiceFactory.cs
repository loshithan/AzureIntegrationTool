namespace AzureIntegrationTool.Domain.Interfaces;

public interface IAzureServiceFactory
{
    IAzureBlobService CreateBlobService();
    // Future services:
    // IAzureServiceBusService CreateServiceBusService();
    // IAzureCosmosDbService CreateCosmosDbService();
    // IAzureKeyVaultService CreateKeyVaultService();
}
