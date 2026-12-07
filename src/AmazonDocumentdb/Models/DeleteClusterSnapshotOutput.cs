using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record DeleteClusterSnapshotOutput
{
    [JsonPropertyName("snapshot")]
    public required ClusterSnapshot Snapshot
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
