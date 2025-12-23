namespace AzureIntegrationTool.Tests;

using AzureIntegrationTool.Application.Interfaces;
using AzureIntegrationTool.Application.Services;
using AzureIntegrationTool.Domain.Entities;
using AzureIntegrationTool.Domain.Interfaces;
using Moq;
using Microsoft.Extensions.Logging;
using Xunit;
using System.Collections.Generic;
using System;
using System.Threading;
using System.Threading.Tasks;

public class BlobOperationsServiceTests
{
    private readonly Mock<IAzureBlobService> _mockBlobService;
    private readonly Mock<ILogger<BlobOperationsService>> _mockLogger;
    private readonly BlobOperationsService _service;

    public BlobOperationsServiceTests()
    {
        _mockBlobService = new Mock<IAzureBlobService>();
        _mockLogger = new Mock<ILogger<BlobOperationsService>>();
        _service = new BlobOperationsService(_mockBlobService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task DisplayAllContainersAsync_WithContainers_DisplaysCorrectly()
    {
        // Arrange
        var containers = new List<ContainerInfo>
        {
            new ContainerInfo { Name = "container1", LastModified = DateTimeOffset.Now },
            new ContainerInfo { Name = "container2", LastModified = DateTimeOffset.Now }
        };

        _mockBlobService
            .Setup(x => x.ListContainersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(containers);

        // Act
        await _service.DisplayAllContainersAsync();

        // Assert
        _mockBlobService.Verify(x => x.ListContainersAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DisplayBlobDetailsAsync_WithValidBlob_DisplaysDetails()
    {
        // Arrange
        var blob = new BlobItem
        {
            Name = "test-blob.txt",
            Size = 1024,
            ContentType = "text/plain",
            LastModified = DateTimeOffset.Now,
            Metadata = new Dictionary<string, string> { { "key", "value" } }
        };

        _mockBlobService
            .Setup(x => x.GetBlobMetadataAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(blob);

        // Act
        await _service.DisplayBlobDetailsAsync("container", "test-blob.txt");

        // Assert
        _mockBlobService.Verify(
            x => x.GetBlobMetadataAsync("container", "test-blob.txt", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DisplayBlobDetailsAsync_WithNullBlob_HandlesMissing()
    {
        // Arrange
        _mockBlobService
            .Setup(x => x.GetBlobMetadataAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((BlobItem?)null);

        // Act
        await _service.DisplayBlobDetailsAsync("container", "missing-blob.txt");

        // Assert
        _mockBlobService.Verify(
            x => x.GetBlobMetadataAsync("container", "missing-blob.txt", It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
