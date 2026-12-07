using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record GlobalCluster
{
    /// <summary>
    /// Contains a user-supplied global cluster identifier. This identifier is the unique key that identifies a global cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalClusterIdentifier")]
    public string? GlobalClusterIdentifier { get; init; }

    /// <summary>
    /// The Amazon Web Services RegionRegion-unique, immutable identifier for the global database cluster. This identifier is found in CloudTrail log entries whenever the KMS customer master key (CMK) for the cluster is accessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalClusterResourceId")]
    public string? GlobalClusterResourceId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the global cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalClusterArn")]
    public string? GlobalClusterArn { get; init; }

    /// <summary>
    /// Specifies the current state of this global cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The Amazon DocumentDB database engine used by the global cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// Indicates the database engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The default database name within the new global cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseName")]
    public string? DatabaseName { get; init; }

    /// <summary>
    /// The storage encryption setting for the global cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageEncrypted")]
    public bool? StorageEncrypted { get; init; }

    /// <summary>
    /// The deletion protection setting for the new global cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtection")]
    public bool? DeletionProtection { get; init; }

    /// <summary>
    /// The list of cluster IDs for secondary clusters within the global cluster. Currently limited to one item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalClusterMembers")]
    public IReadOnlyList<GlobalClusterMember>? GlobalClusterMembers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailoverState")]
    public FailoverState? FailoverState { get; init; }

    /// <summary>
    /// A list of global cluster tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagList")]
    public IReadOnlyList<Tag>? TagList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlobalCluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GlobalClusterIdentifier.ValueEquals(other.GlobalClusterIdentifier)
            && GlobalClusterResourceId.ValueEquals(other.GlobalClusterResourceId)
            && GlobalClusterArn.ValueEquals(other.GlobalClusterArn)
            && Status.ValueEquals(other.Status)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && DatabaseName.ValueEquals(other.DatabaseName)
            && StorageEncrypted.ValueEquals(other.StorageEncrypted)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && GlobalClusterMembers.ValueEquals(other.GlobalClusterMembers)
            && FailoverState.ValueEquals(other.FailoverState)
            && TagList.ValueEquals(other.TagList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GlobalClusterIdentifier);
        hash.AddValue(GlobalClusterResourceId);
        hash.AddValue(GlobalClusterArn);
        hash.AddValue(Status);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(DatabaseName);
        hash.AddValue(StorageEncrypted);
        hash.AddValue(DeletionProtection);
        hash.AddValue(GlobalClusterMembers);
        hash.AddValue(FailoverState);
        hash.AddValue(TagList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
