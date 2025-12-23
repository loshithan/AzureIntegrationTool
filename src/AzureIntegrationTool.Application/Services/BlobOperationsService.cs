namespace AzureIntegrationTool.Application.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AzureIntegrationTool.Application.Interfaces;
using AzureIntegrationTool.Domain.Interfaces;
using Microsoft.Extensions.Logging;

public class BlobOperationsService : IBlobOperationsService
{
    private readonly IAzureBlobService _blobService;
    private readonly ILogger<BlobOperationsService> _logger;

    public BlobOperationsService(IAzureBlobService blobService, ILogger<BlobOperationsService> logger)
    {
        _blobService = blobService;
        _logger = logger;
    }

    public async Task DisplayAllContainersAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Fetching all containers...");
            var containers = await _blobService.ListContainersAsync(cancellationToken);
            
            Console.WriteLine("\n=== Azure Blob Containers ===");
            foreach (var container in containers)
            {
                Console.WriteLine($"  • {container.Name} (Modified: {container.LastModified})");
            }
            Console.WriteLine($"\nTotal containers: {containers.Count()}\n");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing containers");
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public async Task DisplayBlobsInContainerAsync(string containerName, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Fetching blobs from container: {ContainerName}", containerName);
            var blobs = await _blobService.ListBlobsAsync(containerName, cancellationToken);
            
            Console.WriteLine($"\n=== Blobs in '{containerName}' ===");
            foreach (var blob in blobs)
            {
                var size = blob.Size.HasValue ? $"{blob.Size.Value / 1024.0:F2} KB" : "N/A";
                Console.WriteLine($"  • {blob.Name} ({size})");
            }
            Console.WriteLine($"\nTotal blobs: {blobs.Count()}\n");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing blobs in container: {ContainerName}", containerName);
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public async Task DisplayBlobDetailsAsync(string containerName, string blobName, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Fetching blob metadata: {ContainerName}/{BlobName}", containerName, blobName);
            var blob = await _blobService.GetBlobMetadataAsync(containerName, blobName, cancellationToken);
            
            if (blob == null)
            {
                Console.WriteLine($"Blob not found: {containerName}/{blobName}");
                return;
            }

            Console.WriteLine($"\n=== Blob Details: {blobName} ===");
            Console.WriteLine($"  Container: {containerName}");
            Console.WriteLine($"  Size: {(blob.Size.HasValue ? $"{blob.Size.Value / 1024.0:F2} KB" : "N/A")}");
            Console.WriteLine($"  Content Type: {blob.ContentType}");
            Console.WriteLine($"  Last Modified: {blob.LastModified}");
            
            if (blob.Metadata.Any())
            {
                Console.WriteLine("  Metadata:");
                foreach (var kvp in blob.Metadata)
                {
                    Console.WriteLine($"    - {kvp.Key}: {kvp.Value}");
                }
            }
            Console.WriteLine();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting blob details: {ContainerName}/{BlobName}", containerName, blobName);
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
