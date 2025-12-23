namespace AzureIntegrationTool.Domain.Interfaces;

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AzureIntegrationTool.Domain.Entities;

public interface IAzureBlobService
{
    Task<IEnumerable<ContainerInfo>> ListContainersAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<BlobItem>> ListBlobsAsync(string containerName, CancellationToken cancellationToken = default);
    Task<BlobItem?> GetBlobMetadataAsync(string containerName, string blobName, CancellationToken cancellationToken = default);
    Task<Stream> DownloadBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default);
}
