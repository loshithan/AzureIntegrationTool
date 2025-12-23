# Azure Integration Tool - .NET 8 Console Application

Production-ready Azure integration tool built with Clean Architecture.

## Features

- List Azure Blob Storage containers
- List blobs within containers
- Retrieve blob metadata
- Supports Managed Identity (production) and Connection Strings (development)
- Extensible architecture for additional Azure services

## Prerequisites

- .NET 8 SDK
- Azure Storage Account
- Azure CLI (for local development with Managed Identity)

## Local Setup

### 1. Clone and Restore

```bash
dotnet restore
dotnet build
```

### 2. Configure Authentication

**Option A: Connection String (Development)**

Update `appsettings.Development.json`:

```json
{
  "AzureStorage": {
    "ConnectionString": "YOUR_CONNECTION_STRING",
    "UseManagedIdentity": false
  }
}
```

**Option B: Managed Identity (Local Testing)**

```bash
az login
az account set --subscription "YOUR_SUBSCRIPTION_ID"
```

Update `appsettings.json`:

```json
{
  "AzureStorage": {
    "AccountName": "your-storage-account",
    "UseManagedIdentity": true
  }
}
```

Ensure your Azure account has "Storage Blob Data Reader" role.

### 3. Run

```bash
cd src/AzureIntegrationTool.Console
dotnet run
```

## Authentication Flow

1. **Production**: Uses `DefaultAzureCredential` → Managed Identity
2. **Development**: Falls back to Connection String if `UseManagedIdentity = false`

## Architecture

### Clean Architecture Layers

- **Domain**: Entities, interfaces (no dependencies)
- **Application**: Business logic, orchestration
- **Infrastructure**: Azure SDK implementations
- **Console**: Entry point, DI configuration

### Key Patterns

- **Dependency Injection**: Services registered in `Program.cs`
- **Options Pattern**: Strongly-typed configuration
- **Factory Pattern**: `AzureServiceFactory` for service creation
- **Repository Pattern**: Abstracted Azure service access

## Adding a New Azure Service

### Example: Adding Azure Service Bus

1. **Add NuGet Package**

```bash
dotnet add package Azure.Messaging.ServiceBus
```

2. **Create Domain Interface** (`Domain/Interfaces/IAzureServiceBusService.cs`)

```csharp
public interface IAzureServiceBusService
{
    Task SendMessageAsync(string queueName, string message);
    Task<IEnumerable<string>> ReceiveMessagesAsync(string queueName);
}
```

3. **Implement in Infrastructure** (`Infrastructure/Azure/AzureServiceBusService.cs`)

```csharp
public class AzureServiceBusService : IAzureServiceBusService
{
    private readonly ServiceBusClient _client;
    
    public AzureServiceBusService(IOptions<AzureServiceBusOptions> options)
    {
        _client = new ServiceBusClient(/* config */);
    }
    
    // Implementation...
}
```

4. **Register in DI** (`Infrastructure/Extensions/ServiceCollectionExtensions.cs`)

```csharp
services.AddSingleton<IAzureServiceBusService, AzureServiceBusService>();
```

5. **Update Factory**

```csharp
public IAzureServiceBusService CreateServiceBusService() => 
    _serviceProvider.GetRequiredService<IAzureServiceBusService>();
```

## Deployment

### Azure App Service / Container Instance

Set environment variables:

```bash
AzureStorage__AccountName=your-storage-account
AzureStorage__UseManagedIdentity=true
```

Enable Managed Identity and assign "Storage Blob Data Reader" role.

### Azure Functions

Same configuration applies. Use `DefaultAzureCredential`.

## Testing

```bash
dotnet test
```

## Best Practices Implemented

✅ Clean Architecture
✅ SOLID Principles
✅ Async/await throughout
✅ Proper error handling
✅ Structured logging
✅ Configuration abstraction
✅ Managed Identity support
✅ Extensible design

## Future Enhancements

- Azure Key Vault integration
- Azure Service Bus messaging
- Azure Cosmos DB access
- Polly retry policies
- Health checks
- Metrics and telemetry
