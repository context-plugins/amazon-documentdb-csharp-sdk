using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ActionDescribeDbClusterSnapshotAttributesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeDBClusterSnapshotAttributes";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2014-10-31";

    /// <summary>
    /// The identifier for the cluster snapshot to describe the attributes for.
    /// </summary>
    [JsonPropertyName("DBClusterSnapshotIdentifier")]
    public required string DbClusterSnapshotIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
