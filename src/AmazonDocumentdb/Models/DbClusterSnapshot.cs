using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record DbClusterSnapshot
{
    /// <summary>
    /// Provides the list of Amazon EC2 Availability Zones that instances in the cluster snapshot can be restored in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// Specifies the identifier for the cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterSnapshotIdentifier")]
    public string? DbClusterSnapshotIdentifier { get; init; }

    /// <summary>
    /// Specifies the cluster identifier of the cluster that this cluster snapshot was created from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterIdentifier")]
    public string? DbClusterIdentifier { get; init; }

    /// <summary>
    /// Provides the time when the snapshot was taken, in UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotCreateTime")]
    public DateTimeOffset? SnapshotCreateTime { get; init; }

    /// <summary>
    /// Specifies the name of the database engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// Specifies the status of this cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// Specifies the port that the cluster was listening on at the time of the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// Provides the virtual private cloud (VPC) ID that is associated with the cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// Specifies the time when the cluster was created, in Universal Coordinated Time (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterCreateTime")]
    public DateTimeOffset? ClusterCreateTime { get; init; }

    /// <summary>
    /// Provides the master user name for the cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUsername")]
    public string? MasterUsername { get; init; }

    /// <summary>
    /// Provides the version of the database engine for this cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// Provides the type of the cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotType")]
    public string? SnapshotType { get; init; }

    /// <summary>
    /// Specifies the percentage of the estimated data that has been transferred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PercentProgress")]
    public int? PercentProgress { get; init; }

    /// <summary>
    /// Specifies whether the cluster snapshot is encrypted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageEncrypted")]
    public bool? StorageEncrypted { get; init; }

    /// <summary>
    /// If StorageEncrypted is true, the KMS key identifier for the encrypted cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the cluster snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterSnapshotArn")]
    public string? DbClusterSnapshotArn { get; init; }

    /// <summary>
    /// If the cluster snapshot was copied from a source cluster snapshot, the ARN for the source cluster snapshot; otherwise, a null value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDBClusterSnapshotArn")]
    public string? SourceDbClusterSnapshotArn { get; init; }

    /// <summary>
    /// Storage type associated with your cluster snapshot For information on storage types for Amazon DocumentDB clusters, see Cluster storage configurations in the Amazon DocumentDB Developer Guide. Valid values for storage type - standard | iopt1 Default value is standard
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public string? StorageType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DbClusterSnapshot? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && DbClusterSnapshotIdentifier.ValueEquals(other.DbClusterSnapshotIdentifier)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && SnapshotCreateTime.ValueEquals(other.SnapshotCreateTime)
            && Engine.ValueEquals(other.Engine)
            && Status.ValueEquals(other.Status)
            && Port.ValueEquals(other.Port)
            && VpcId.ValueEquals(other.VpcId)
            && ClusterCreateTime.ValueEquals(other.ClusterCreateTime)
            && MasterUsername.ValueEquals(other.MasterUsername)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && SnapshotType.ValueEquals(other.SnapshotType)
            && PercentProgress.ValueEquals(other.PercentProgress)
            && StorageEncrypted.ValueEquals(other.StorageEncrypted)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && DbClusterSnapshotArn.ValueEquals(other.DbClusterSnapshotArn)
            && SourceDbClusterSnapshotArn.ValueEquals(other.SourceDbClusterSnapshotArn)
            && StorageType.ValueEquals(other.StorageType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(DbClusterSnapshotIdentifier);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(SnapshotCreateTime);
        hash.AddValue(Engine);
        hash.AddValue(Status);
        hash.AddValue(Port);
        hash.AddValue(VpcId);
        hash.AddValue(ClusterCreateTime);
        hash.AddValue(MasterUsername);
        hash.AddValue(EngineVersion);
        hash.AddValue(SnapshotType);
        hash.AddValue(PercentProgress);
        hash.AddValue(StorageEncrypted);
        hash.AddValue(KmsKeyId);
        hash.AddValue(DbClusterSnapshotArn);
        hash.AddValue(SourceDbClusterSnapshotArn);
        hash.AddValue(StorageType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
