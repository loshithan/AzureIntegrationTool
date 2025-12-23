using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using AzureIntegrationTool.Domain.Entities;
using AzureIntegrationTool.Domain.Interfaces;
using AzureIntegrationTool.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AzureIntegrationTool.Infrastructure.Azure;

public class AzureBlobService : IAzureBlobService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly ILogger<AzureBlobService> _logger;

    public AzureBlobService(IOptions<AzureStorageOptions> options, ILogger<AzureBlobService> logger)
    {
        _logger = logger;
        var config = options.Value;

        _blobServiceClient = CreateBlobServiceClient(config);
        _logger.LogInformation("Azure Blob Service initialized for account: {AccountName}", config.AccountName);
    }

    private static BlobServiceClient CreateBlobServiceClient(AzureStorageOptions config)
    {
        if (config.UseManagedIdentity && !string.IsNullOrEmpty(config.BlobEndpoint))
        {
            var blobUri = new Uri(config.BlobEndpoint);
            return new BlobServiceClient(blobUri, new DefaultAzureCredential());
        }

        if (!string.IsNullOrEmpty(config.ConnectionString))
        {
            return new BlobServiceClient(config.ConnectionString);
        }

        throw new InvalidOperationException("Azure Storage configuration is invalid. Provide either BlobEndpoint (for Managed Identity) or ConnectionString.");
    }

    public async Task<IEnumerable<ContainerInfo>> ListContainersAsync(CancellationToken cancellationToken = default)
    {
        var containers = new List<ContainerInfo>();

        await foreach (var container in _blobServiceClient.GetBlobContainersAsync(cancellationToken: cancellationToken))
        {
            containers.Add(new ContainerInfo
            {
                Name = container.Name,
                LastModified = container.Properties.LastModified,
                Metadata = container.Properties.Metadata.ToDictionary(k => k.Key, v => v.Value)
            });
        }

        return containers;
    }

    public async Task<IEnumerable<Domain.Entities.BlobItem>> ListBlobsAsync(string containerName, CancellationToken cancellationToken = default)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobs = new List<Domain.Entities.BlobItem>();

        await foreach (var blobItem in containerClient.GetBlobsAsync(cancellationToken: cancellationToken))
        {
            blobs.Add(new Domain.Entities.BlobItem
            {
                Name = blobItem.Name,
                Size = blobItem.Properties.ContentLength,
                LastModified = blobItem.Properties.LastModified,
                ContentType = blobItem.Properties.ContentType ?? "application/octet-stream",
                Metadata = blobItem.Metadata.ToDictionary(k => k.Key, v => v.Value)
            });
        }

        return blobs;
    }

    public async Task<Domain.Entities.BlobItem?> GetBlobMetadataAsync(string containerName, string blobName, CancellationToken cancellationToken = default)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        try
        {
            var properties = await blobClient.GetPropertiesAsync(cancellationToken: cancellationToken);

            return new Domain.Entities.BlobItem
            {
                Name = blobName,
                Size = properties.Value.ContentLength,
                LastModified = properties.Value.LastModified,
                ContentType = properties.Value.ContentType,
                Metadata = properties.Value.Metadata.ToDictionary(k => k.Key, v => v.Value)
            };
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            _logger.LogWarning("Blob not found: {ContainerName}/{BlobName}", containerName, blobName);
            return null;
        }
    }

    public async Task<Stream> DownloadBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        var response = await blobClient.DownloadStreamingAsync(cancellationToken: cancellationToken);
        return response.Value.Content;
    }
}
