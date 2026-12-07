using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ClusterSnapshotInList
{
    /// <summary>
    /// The name of the elastic cluster snapshot.
    /// </summary>
    [JsonPropertyName("snapshotName")]
    public required string SnapshotName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN identifier of the elastic cluster snapshot.
    /// </summary>
    [JsonPropertyName("snapshotArn")]
    public required string SnapshotArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN identifier of the elastic cluster.
    /// </summary>
    [JsonPropertyName("clusterArn")]
    public required string ClusterArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the elastic cluster snapshot.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the elastic cluster snapshot was created in Universal Coordinated Time (UTC).
    /// </summary>
    [JsonPropertyName("snapshotCreationTime")]
    public required string SnapshotCreationTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
