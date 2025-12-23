namespace AzureIntegrationTool.Domain.Entities;

using System;
using System.Collections.Generic;

public class ContainerInfo
{
    public string Name { get; set; } = string.Empty;
    public DateTimeOffset? LastModified { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}
