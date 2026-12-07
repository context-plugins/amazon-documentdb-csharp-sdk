using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record Cluster
{
    /// <summary>
    /// The name of the elastic cluster.
    /// </summary>
    [JsonPropertyName("clusterName")]
    public required string ClusterName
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
    /// The status of the elastic cluster.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL used to connect to the elastic cluster.
    /// </summary>
    [JsonPropertyName("clusterEndpoint")]
    public required string ClusterEndpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the elastic cluster was created in Universal Coordinated Time (UTC).
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the elastic cluster administrator.
    /// </summary>
    [JsonPropertyName("adminUserName")]
    public required string AdminUserName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The authentication type for the elastic cluster.
    /// </summary>
    [JsonPropertyName("authType")]
    public required string AuthType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of vCPUs assigned to each elastic cluster shard. Maximum is 64. Allowed values are 2, 4, 8, 16, 32, 64.
    /// </summary>
    [JsonPropertyName("shardCapacity")]
    public required int ShardCapacity { get; init; }

    /// <summary>
    /// The number of shards assigned to the elastic cluster. Maximum is 32.
    /// </summary>
    [JsonPropertyName("shardCount")]
    public required int ShardCount { get; init; }

    /// <summary>
    /// A list of EC2 VPC security groups associated with thie elastic cluster.
    /// </summary>
    [JsonPropertyName("vpcSecurityGroupIds")]
    public required IReadOnlyList<string> VpcSecurityGroupIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon EC2 subnet IDs for the elastic cluster.
    /// </summary>
    [JsonPropertyName("subnetIds")]
    public required IReadOnlyList<string> SubnetIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The weekly time range during which system maintenance can occur, in Universal Coordinated Time (UTC). Format: ddd:hh24:mi-ddd:hh24:mi
    /// </summary>
    [JsonPropertyName("preferredMaintenanceWindow")]
    public required string PreferredMaintenanceWindow
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The KMS key identifier to use to encrypt the elastic cluster.
    /// </summary>
    [JsonPropertyName("kmsKeyId")]
    public required string KmsKeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The total number of shards in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shards")]
    public IReadOnlyList<Shard>? Shards { get; init; }

    /// <summary>
    /// The number of days for which automatic snapshots are retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("backupRetentionPeriod")]
    public int? BackupRetentionPeriod { get; init; }

    /// <summary>
    /// The daily time range during which automated backups are created if automated backups are enabled, as determined by backupRetentionPeriod.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preferredBackupWindow")]
    public string? PreferredBackupWindow { get; init; }

    /// <summary>
    /// The number of replica instances applying to all shards in the cluster. A shardInstanceCount value of 1 means there is one writer instance, and any additional instances are replicas that can be used for reads and to improve availability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shardInstanceCount")]
    public int? ShardInstanceCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Cluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterName.ValueEquals(other.ClusterName)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && Status.ValueEquals(other.Status)
            && ClusterEndpoint.ValueEquals(other.ClusterEndpoint)
            && CreateTime.ValueEquals(other.CreateTime)
            && AdminUserName.ValueEquals(other.AdminUserName)
            && AuthType.ValueEquals(other.AuthType)
            && ShardCapacity.ValueEquals(other.ShardCapacity)
            && ShardCount.ValueEquals(other.ShardCount)
            && VpcSecurityGroupIds.ValueEquals(other.VpcSecurityGroupIds)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && Shards.ValueEquals(other.Shards)
            && BackupRetentionPeriod.ValueEquals(other.BackupRetentionPeriod)
            && PreferredBackupWindow.ValueEquals(other.PreferredBackupWindow)
            && ShardInstanceCount.ValueEquals(other.ShardInstanceCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterName);
        hash.AddValue(ClusterArn);
        hash.AddValue(Status);
        hash.AddValue(ClusterEndpoint);
        hash.AddValue(CreateTime);
        hash.AddValue(AdminUserName);
        hash.AddValue(AuthType);
        hash.AddValue(ShardCapacity);
        hash.AddValue(ShardCount);
        hash.AddValue(VpcSecurityGroupIds);
        hash.AddValue(SubnetIds);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(KmsKeyId);
        hash.AddValue(Shards);
        hash.AddValue(BackupRetentionPeriod);
        hash.AddValue(PreferredBackupWindow);
        hash.AddValue(ShardInstanceCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
