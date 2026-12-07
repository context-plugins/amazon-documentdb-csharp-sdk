using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record StartDbClusterMessage
{
    /// <summary>
    /// The identifier of the cluster to restart. Example: docdb-2019-05-28-15-24-52
    /// </summary>
    [JsonPropertyName("DBClusterIdentifier")]
    public required string DbClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
