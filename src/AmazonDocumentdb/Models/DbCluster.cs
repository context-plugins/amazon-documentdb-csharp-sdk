using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record DbCluster
{
    /// <summary>
    /// Provides the list of Amazon EC2 Availability Zones that instances in the cluster can be created in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// Specifies the number of days for which automatic snapshots are retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupRetentionPeriod")]
    public int? BackupRetentionPeriod { get; init; }

    /// <summary>
    /// Contains a user-supplied cluster identifier. This identifier is the unique key that identifies a cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterIdentifier")]
    public string? DbClusterIdentifier { get; init; }

    /// <summary>
    /// Specifies the name of the cluster parameter group for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterParameterGroup")]
    public string? DbClusterParameterGroup { get; init; }

    /// <summary>
    /// Specifies information on the subnet group that is associated with the cluster, including the name, description, and subnets in the subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSubnetGroup")]
    public string? DbSubnetGroup { get; init; }

    /// <summary>
    /// Specifies the current state of this cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// Specifies the progress of the operation as a percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PercentProgress")]
    public string? PercentProgress { get; init; }

    /// <summary>
    /// The earliest time to which a database can be restored with point-in-time restore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EarliestRestorableTime")]
    public DateTimeOffset? EarliestRestorableTime { get; init; }

    /// <summary>
    /// Specifies the connection endpoint for the primary instance of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoint")]
    public string? Endpoint { get; init; }

    /// <summary>
    /// The reader endpoint for the cluster. The reader endpoint for a cluster load balances connections across the Amazon DocumentDB replicas that are available in a cluster. As clients request new connections to the reader endpoint, Amazon DocumentDB distributes the connection requests among the Amazon DocumentDB replicas in the cluster. This functionality can help balance your read workload across multiple Amazon DocumentDB replicas in your cluster. If a failover occurs, and the Amazon DocumentDB replica that you are connected to is promoted to be the primary instance, your connection is dropped. T
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReaderEndpoint")]
    public string? ReaderEndpoint { get; init; }

    /// <summary>
    /// Specifies whether the cluster has instances in multiple Availability Zones.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiAZ")]
    public bool? MultiAz { get; init; }

    /// <summary>
    /// Provides the name of the database engine to be used for this cluster.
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
    /// Specifies the latest time to which a database can be restored with point-in-time restore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestRestorableTime")]
    public DateTimeOffset? LatestRestorableTime { get; init; }

    /// <summary>
    /// Specifies the port that the database engine is listening on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// Contains the master user name for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUsername")]
    public string? MasterUsername { get; init; }

    /// <summary>
    /// Specifies the daily time range during which automated backups are created if automated backups are enabled, as determined by the BackupRetentionPeriod.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredBackupWindow")]
    public string? PreferredBackupWindow { get; init; }

    /// <summary>
    /// Specifies the weekly time range during which system maintenance can occur, in Universal Coordinated Time (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    /// <summary>
    /// Contains the identifier of the source cluster if this cluster is a secondary cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationSourceIdentifier")]
    public string? ReplicationSourceIdentifier { get; init; }

    /// <summary>
    /// Contains one or more identifiers of the secondary clusters that are associated with this cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadReplicaIdentifiers")]
    public IReadOnlyList<string>? ReadReplicaIdentifiers { get; init; }

    /// <summary>
    /// Provides the list of instances that make up the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterMembers")]
    public IReadOnlyList<DbClusterMember>? DbClusterMembers { get; init; }

    /// <summary>
    /// Provides a list of virtual private cloud (VPC) security groups that the cluster belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSecurityGroups")]
    public IReadOnlyList<VpcSecurityGroupMembership>? VpcSecurityGroups { get; init; }

    /// <summary>
    /// Specifies the ID that Amazon Route 53 assigns when you create a hosted zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostedZoneId")]
    public string? HostedZoneId { get; init; }

    /// <summary>
    /// Specifies whether the cluster is encrypted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageEncrypted")]
    public bool? StorageEncrypted { get; init; }

    /// <summary>
    /// If StorageEncrypted is true, the KMS key identifier for the encrypted cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The Amazon Web Services Region-unique, immutable identifier for the cluster. This identifier is found in CloudTrail log entries whenever the KMS key for the cluster is accessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbClusterResourceId")]
    public string? DbClusterResourceId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterArn")]
    public string? DbClusterArn { get; init; }

    /// <summary>
    /// Provides a list of the Identity and Access Management (IAM) roles that are associated with the cluster. (IAM) roles that are associated with a cluster grant permission for the cluster to access other Amazon Web Services services on your behalf.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedRoles")]
    public IReadOnlyList<DbClusterRole>? AssociatedRoles { get; init; }

    /// <summary>
    /// Identifies the clone group to which the DB cluster is associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloneGroupId")]
    public string? CloneGroupId { get; init; }

    /// <summary>
    /// Specifies the time when the cluster was created, in Universal Coordinated Time (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterCreateTime")]
    public DateTimeOffset? ClusterCreateTime { get; init; }

    /// <summary>
    /// A list of log types that this cluster is configured to export to Amazon CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnabledCloudwatchLogsExports")]
    public IReadOnlyList<string>? EnabledCloudwatchLogsExports { get; init; }

    /// <summary>
    /// Specifies whether this cluster can be deleted. If DeletionProtection is enabled, the cluster cannot be deleted unless it is modified and DeletionProtection is disabled. DeletionProtection protects clusters from being accidentally deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtection")]
    public bool? DeletionProtection { get; init; }

    /// <summary>
    /// The next time you can modify the Amazon DocumentDB cluster to use the iopt1 storage type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IOOptimizedNextAllowedModificationTime")]
    public DateTimeOffset? IoOptimizedNextAllowedModificationTime { get; init; }

    /// <summary>
    /// Storage type associated with your cluster For information on storage types for Amazon DocumentDB clusters, see Cluster storage configurations in the Amazon DocumentDB Developer Guide. Valid values for storage type - standard | iopt1 Default value is standard
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public string? StorageType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessV2ScalingConfiguration")]
    public ServerlessV2ScalingConfigurationInfo? ServerlessV2ScalingConfiguration { get; init; }

    /// <summary>
    /// The version of the Amazon DocumentDB Serverless platform used by the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessV2PlatformVersion")]
    public string? ServerlessV2PlatformVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUserSecret")]
    public ClusterMasterUserSecret? MasterUserSecret { get; init; }

    /// <summary>
    /// The network type of the cluster. The network type is determined by the DBSubnetGroup specified for the cluster. A DBSubnetGroup can support only the IPv4 protocol or the IPv4 and the IPv6 protocols (DUAL). For more information, see DocumentDB clusters in a VPC in the Amazon DocumentDB Developer Guide. Valid Values: IPV4 | DUAL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public string? NetworkType { get; init; }

    /// <summary>
    /// Specifies whether to copy all tags from the DB cluster to snapshots of the DB cluster. The default is not to copy them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CopyTagsToSnapshot")]
    public bool? CopyTagsToSnapshot { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DbCluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && BackupRetentionPeriod.ValueEquals(other.BackupRetentionPeriod)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && DbClusterParameterGroup.ValueEquals(other.DbClusterParameterGroup)
            && DbSubnetGroup.ValueEquals(other.DbSubnetGroup)
            && Status.ValueEquals(other.Status)
            && PercentProgress.ValueEquals(other.PercentProgress)
            && EarliestRestorableTime.ValueEquals(other.EarliestRestorableTime)
            && Endpoint.ValueEquals(other.Endpoint)
            && ReaderEndpoint.ValueEquals(other.ReaderEndpoint)
            && MultiAz.ValueEquals(other.MultiAz)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && LatestRestorableTime.ValueEquals(other.LatestRestorableTime)
            && Port.ValueEquals(other.Port)
            && MasterUsername.ValueEquals(other.MasterUsername)
            && PreferredBackupWindow.ValueEquals(other.PreferredBackupWindow)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && ReplicationSourceIdentifier.ValueEquals(other.ReplicationSourceIdentifier)
            && ReadReplicaIdentifiers.ValueEquals(other.ReadReplicaIdentifiers)
            && DbClusterMembers.ValueEquals(other.DbClusterMembers)
            && VpcSecurityGroups.ValueEquals(other.VpcSecurityGroups)
            && HostedZoneId.ValueEquals(other.HostedZoneId)
            && StorageEncrypted.ValueEquals(other.StorageEncrypted)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && DbClusterResourceId.ValueEquals(other.DbClusterResourceId)
            && DbClusterArn.ValueEquals(other.DbClusterArn)
            && AssociatedRoles.ValueEquals(other.AssociatedRoles)
            && CloneGroupId.ValueEquals(other.CloneGroupId)
            && ClusterCreateTime.ValueEquals(other.ClusterCreateTime)
            && EnabledCloudwatchLogsExports.ValueEquals(other.EnabledCloudwatchLogsExports)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && IoOptimizedNextAllowedModificationTime.ValueEquals(other.IoOptimizedNextAllowedModificationTime)
            && StorageType.ValueEquals(other.StorageType)
            && ServerlessV2ScalingConfiguration.ValueEquals(other.ServerlessV2ScalingConfiguration)
            && ServerlessV2PlatformVersion.ValueEquals(other.ServerlessV2PlatformVersion)
            && MasterUserSecret.ValueEquals(other.MasterUserSecret)
            && NetworkType.ValueEquals(other.NetworkType)
            && CopyTagsToSnapshot.ValueEquals(other.CopyTagsToSnapshot)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(BackupRetentionPeriod);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(DbClusterParameterGroup);
        hash.AddValue(DbSubnetGroup);
        hash.AddValue(Status);
        hash.AddValue(PercentProgress);
        hash.AddValue(EarliestRestorableTime);
        hash.AddValue(Endpoint);
        hash.AddValue(ReaderEndpoint);
        hash.AddValue(MultiAz);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(LatestRestorableTime);
        hash.AddValue(Port);
        hash.AddValue(MasterUsername);
        hash.AddValue(PreferredBackupWindow);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(ReplicationSourceIdentifier);
        hash.AddValue(ReadReplicaIdentifiers);
        hash.AddValue(DbClusterMembers);
        hash.AddValue(VpcSecurityGroups);
        hash.AddValue(HostedZoneId);
        hash.AddValue(StorageEncrypted);
        hash.AddValue(KmsKeyId);
        hash.AddValue(DbClusterResourceId);
        hash.AddValue(DbClusterArn);
        hash.AddValue(AssociatedRoles);
        hash.AddValue(CloneGroupId);
        hash.AddValue(ClusterCreateTime);
        hash.AddValue(EnabledCloudwatchLogsExports);
        hash.AddValue(DeletionProtection);
        hash.AddValue(IoOptimizedNextAllowedModificationTime);
        hash.AddValue(StorageType);
        hash.AddValue(ServerlessV2ScalingConfiguration);
        hash.AddValue(ServerlessV2PlatformVersion);
        hash.AddValue(MasterUserSecret);
        hash.AddValue(NetworkType);
        hash.AddValue(CopyTagsToSnapshot);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
