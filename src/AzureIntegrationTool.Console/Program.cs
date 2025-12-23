using System;
using System.Threading.Tasks;
using AzureIntegrationTool.Application.Interfaces;
using AzureIntegrationTool.Application.Services;
using AzureIntegrationTool.Infrastructure.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        config.AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", optional: true);
        config.AddEnvironmentVariables();
    })
    .ConfigureServices((context, services) =>
    {
        // Register Infrastructure
        services.AddAzureInfrastructure(context.Configuration);

        // Register Application Services
        services.AddScoped<IBlobOperationsService, BlobOperationsService>();
    })
    .ConfigureLogging(logging =>
    {
        logging.ClearProviders();
        logging.AddConsole();
        logging.SetMinimumLevel(LogLevel.Information);
    })
    .Build();

// Run the application
await RunApplicationAsync(host.Services);

static async Task RunApplicationAsync(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var blobOperations = scope.ServiceProvider.GetRequiredService<IBlobOperationsService>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    logger.LogInformation("Azure Integration Tool Started");

    try
    {
        // Display all containers
        await blobOperations.DisplayAllContainersAsync();

        // Example: Display blobs in a specific container (uncomment and modify)
        // await blobOperations.DisplayBlobsInContainerAsync("my-container");

        // Example: Display blob details (uncomment and modify)
        // await blobOperations.DisplayBlobDetailsAsync("my-container", "my-blob.txt");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Application failed");
        Environment.Exit(1);
    }

    logger.LogInformation("Azure Integration Tool Completed");
    return;
}
