namespace AzureIntegrationTool.Infrastructure.Extensions;

using AzureIntegrationTool.Domain.Interfaces;
using AzureIntegrationTool.Infrastructure.Azure;
using AzureIntegrationTool.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAzureInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Bind configuration
        services.Configure<AzureStorageOptions>(configuration.GetSection(AzureStorageOptions.SectionName));

        // Register Azure services
        services.AddSingleton<IAzureBlobService, AzureBlobService>();
        services.AddSingleton<IAzureServiceFactory, AzureServiceFactory>();

        // Future services:
        // services.AddSingleton<IAzureServiceBusService, AzureServiceBusService>();
        // services.AddSingleton<IAzureCosmosDbService, AzureCosmosDbService>();

        return services;
    }
}
