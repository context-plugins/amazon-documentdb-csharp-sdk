using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ClusterRequestUpdateCluster
{
    /// <summary>
    /// The authentication type used to determine where to fetch the password used for accessing the elastic cluster. Valid types are PLAIN_TEXT or SECRET_ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authType")]
    public string? AuthType { get; init; }

    /// <summary>
    /// The number of vCPUs assigned to each elastic cluster shard. Maximum is 64. Allowed values are 2, 4, 8, 16, 32, 64.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shardCapacity")]
    public int? ShardCapacity { get; init; }

    /// <summary>
    /// The number of shards assigned to the elastic cluster. Maximum is 32.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shardCount")]
    public int? ShardCount { get; init; }

    /// <summary>
    /// A list of EC2 VPC security groups to associate with the elastic cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcSecurityGroupIds")]
    public IReadOnlyList<string>? VpcSecurityGroupIds { get; init; }

    /// <summary>
    /// The Amazon EC2 subnet IDs for the elastic cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The password associated with the elastic cluster administrator. This password can contain any printable ASCII character except forward slash (/), double quote ("), or the "at" symbol (@). Constraints: Must contain from 8 to 100 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adminUserPassword")]
    public string? AdminUserPassword { get; init; }

    /// <summary>
    /// The client token for the elastic cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The weekly time range during which system maintenance can occur, in Universal Coordinated Time (UTC). Format: ddd:hh24:mi-ddd:hh24:mi Default: a 30-minute window selected at random from an 8-hour block of time for each Amazon Web Services Region, occurring on a random day of the week. Valid days: Mon, Tue, Wed, Thu, Fri, Sat, Sun Constraints: Minimum 30-minute window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    /// <summary>
    /// The number of days for which automatic snapshots are retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("backupRetentionPeriod")]
    public int? BackupRetentionPeriod { get; init; }

    /// <summary>
    /// The daily time range during which automated backups are created if automated backups are enabled, as determined by the backupRetentionPeriod.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preferredBackupWindow")]
    public string? PreferredBackupWindow { get; init; }

    /// <summary>
    /// The number of replica instances applying to all shards in the elastic cluster. A shardInstanceCount value of 1 means there is one writer instance, and any additional instances are replicas that can be used for reads and to improve availability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shardInstanceCount")]
    public int? ShardInstanceCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClusterRequestUpdateCluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthType.ValueEquals(other.AuthType)
            && ShardCapacity.ValueEquals(other.ShardCapacity)
            && ShardCount.ValueEquals(other.ShardCount)
            && VpcSecurityGroupIds.ValueEquals(other.VpcSecurityGroupIds)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && AdminUserPassword.ValueEquals(other.AdminUserPassword)
            && ClientToken.ValueEquals(other.ClientToken)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && BackupRetentionPeriod.ValueEquals(other.BackupRetentionPeriod)
            && PreferredBackupWindow.ValueEquals(other.PreferredBackupWindow)
            && ShardInstanceCount.ValueEquals(other.ShardInstanceCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuthType);
        hash.AddValue(ShardCapacity);
        hash.AddValue(ShardCount);
        hash.AddValue(VpcSecurityGroupIds);
        hash.AddValue(SubnetIds);
        hash.AddValue(AdminUserPassword);
        hash.AddValue(ClientToken);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(BackupRetentionPeriod);
        hash.AddValue(PreferredBackupWindow);
        hash.AddValue(ShardInstanceCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
