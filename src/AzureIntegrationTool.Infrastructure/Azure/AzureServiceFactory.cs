namespace AzureIntegrationTool.Infrastructure.Azure;

using System;
using AzureIntegrationTool.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;

public class AzureServiceFactory : IAzureServiceFactory
{
    private readonly IServiceProvider _serviceProvider;

    public AzureServiceFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IAzureBlobService CreateBlobService()
    {
        return _serviceProvider.GetRequiredService<IAzureBlobService>();
    }

    // Future implementations:
    // public IAzureServiceBusService CreateServiceBusService() => 
    //     _serviceProvider.GetRequiredService<IAzureServiceBusService>();
}
