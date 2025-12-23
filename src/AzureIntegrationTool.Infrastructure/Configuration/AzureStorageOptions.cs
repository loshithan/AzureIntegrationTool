namespace AzureIntegrationTool.Infrastructure.Configuration;

public class AzureStorageOptions
{
    public const string SectionName = "AzureStorage";

    public string AccountName { get; set; } = string.Empty;
    public string? ConnectionString { get; set; }
    public string? BlobEndpoint { get; set; }
    public bool UseManagedIdentity { get; set; } = true;
}
