using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ApplyPendingMaintenanceActionOutput
{
    [JsonPropertyName("resourcePendingMaintenanceAction")]
    public required ResourcePendingMaintenanceAction ResourcePendingMaintenanceAction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
