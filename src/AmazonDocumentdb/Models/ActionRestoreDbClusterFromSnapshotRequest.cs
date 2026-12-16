using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ActionRestoreDbClusterFromSnapshotRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "RestoreDBClusterFromSnapshot";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2014-10-31";

    /// <summary>
    /// Provides the list of Amazon EC2 Availability Zones that instances in the restored DB cluster can be created in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// The name of the cluster to create from the snapshot or cluster snapshot. This parameter isn't case sensitive. Constraints: Must contain from 1 to 63 letters, numbers, or hyphens. The first character must be a letter. Cannot end with a hyphen or contain two consecutive hyphens. Example: my-snapshot-id
    /// </summary>
    [JsonPropertyName("DBClusterIdentifier")]
    public required string DbClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier for the snapshot or cluster snapshot to restore from. You can use either the name or the Amazon Resource Name (ARN) to specify a cluster snapshot. However, you can use only the ARN to specify a snapshot. Constraints: Must match the identifier of an existing snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotIdentifier")]
    public required string SnapshotIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The database engine to use for the new cluster. Default: The same as source. Constraint: Must be compatible with the engine of the source.
    /// </summary>
    [JsonPropertyName("Engine")]
    public required string Engine
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the database engine to use for the new cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The port number on which the new cluster accepts connections. Constraints: Must be a value from 1150 to 65535. Default: The same port as the original cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// The name of the subnet group to use for the new cluster. Constraints: If provided, must match the name of an existing DBSubnetGroup. Example: mySubnetgroup
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSubnetGroupName")]
    public string? DbSubnetGroupName { get; init; }

    /// <summary>
    /// A list of virtual private cloud (VPC) security groups that the new cluster will belong to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSecurityGroupIds")]
    public IReadOnlyList<string>? VpcSecurityGroupIds { get; init; }

    /// <summary>
    /// The tags to be assigned to the restored cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The KMS key identifier to use when restoring an encrypted cluster from a DB snapshot or cluster snapshot. The KMS key identifier is the Amazon Resource Name (ARN) for the KMS encryption key. If you are restoring a cluster with the same Amazon Web Services account that owns the KMS encryption key used to encrypt the new cluster, then you can use the KMS key alias instead of the ARN for the KMS encryption key. If you do not specify a value for the KmsKeyId parameter, then the following occurs: If the snapshot or cluster snapshot in SnapshotIdentifier is encrypted, then the restored cluster is en
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// A list of log types that must be enabled for exporting to Amazon CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableCloudwatchLogsExports")]
    public IReadOnlyList<string>? EnableCloudwatchLogsExports { get; init; }

    /// <summary>
    /// Specifies whether this cluster can be deleted. If DeletionProtection is enabled, the cluster cannot be deleted unless it is modified and DeletionProtection is disabled. DeletionProtection protects clusters from being accidentally deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtection")]
    public bool? DeletionProtection { get; init; }

    /// <summary>
    /// The name of the DB cluster parameter group to associate with this DB cluster. Type: String. Required: No. If this argument is omitted, the default DB cluster parameter group is used. If supplied, must match the name of an existing default DB cluster parameter group. The string must consist of from 1 to 255 letters, numbers or hyphens. Its first character must be a letter, and it cannot end with a hyphen or contain two consecutive hyphens.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterParameterGroupName")]
    public string? DbClusterParameterGroupName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessV2ScalingConfiguration")]
    public ServerlessV2ScalingConfiguration? ServerlessV2ScalingConfiguration { get; init; }

    /// <summary>
    /// The storage type to associate with the DB cluster. For information on storage types for Amazon DocumentDB clusters, see Cluster storage configurations in the Amazon DocumentDB Developer Guide. Valid values for storage type - standard | iopt1 Default value is standard
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public string? StorageType { get; init; }

    /// <summary>
    /// The network type of the cluster. The network type is determined by the DBSubnetGroup specified for the cluster. A DBSubnetGroup can support only the IPv4 protocol or the IPv4 and the IPv6 protocols (DUAL). For more information, see DocumentDB clusters in a VPC in the Amazon DocumentDB Developer Guide. Valid Values: IPV4 | DUAL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public string? NetworkType { get; init; }

    /// <summary>
    /// Specifies whether to copy all tags from the restored DB cluster to snapshots of the restored DB cluster. The default is not to copy them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CopyTagsToSnapshot")]
    public bool? CopyTagsToSnapshot { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionRestoreDbClusterFromSnapshotRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && SnapshotIdentifier.ValueEquals(other.SnapshotIdentifier)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && Port.ValueEquals(other.Port)
            && DbSubnetGroupName.ValueEquals(other.DbSubnetGroupName)
            && VpcSecurityGroupIds.ValueEquals(other.VpcSecurityGroupIds)
            && Tags.ValueEquals(other.Tags)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && EnableCloudwatchLogsExports.ValueEquals(other.EnableCloudwatchLogsExports)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && DbClusterParameterGroupName.ValueEquals(other.DbClusterParameterGroupName)
            && ServerlessV2ScalingConfiguration.ValueEquals(other.ServerlessV2ScalingConfiguration)
            && StorageType.ValueEquals(other.StorageType)
            && NetworkType.ValueEquals(other.NetworkType)
            && CopyTagsToSnapshot.ValueEquals(other.CopyTagsToSnapshot)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(SnapshotIdentifier);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(Port);
        hash.AddValue(DbSubnetGroupName);
        hash.AddValue(VpcSecurityGroupIds);
        hash.AddValue(Tags);
        hash.AddValue(KmsKeyId);
        hash.AddValue(EnableCloudwatchLogsExports);
        hash.AddValue(DeletionProtection);
        hash.AddValue(DbClusterParameterGroupName);
        hash.AddValue(ServerlessV2ScalingConfiguration);
        hash.AddValue(StorageType);
        hash.AddValue(NetworkType);
        hash.AddValue(CopyTagsToSnapshot);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
