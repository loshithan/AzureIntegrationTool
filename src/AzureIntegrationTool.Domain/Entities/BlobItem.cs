namespace AzureIntegrationTool.Domain.Entities;

using System;
using System.Collections.Generic;

public class BlobItem
{
    public string Name { get; set; } = string.Empty;
    public long? Size { get; set; }
    public DateTimeOffset? LastModified { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public Dictionary<string, string> Metadata { get; set; } = new();
}
