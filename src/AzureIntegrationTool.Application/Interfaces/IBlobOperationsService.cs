namespace AzureIntegrationTool.Application.Interfaces;

using System.Threading;
using System.Threading.Tasks;
using AzureIntegrationTool.Domain.Entities;

public interface IBlobOperationsService
{
    Task DisplayAllContainersAsync(CancellationToken cancellationToken = default);
    Task DisplayBlobsInContainerAsync(string containerName, CancellationToken cancellationToken = default);
    Task DisplayBlobDetailsAsync(string containerName, string blobName, CancellationToken cancellationToken = default);
}
