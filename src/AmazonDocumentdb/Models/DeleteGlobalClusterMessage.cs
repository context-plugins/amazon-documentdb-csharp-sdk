using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record DeleteGlobalClusterMessage
{
    /// <summary>
    /// The cluster identifier of the global cluster being deleted.
    /// </summary>
    [JsonPropertyName("GlobalClusterIdentifier")]
    public required string GlobalClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
