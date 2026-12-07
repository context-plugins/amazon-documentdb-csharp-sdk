using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ClusterRequest
{
    /// <summary>
    /// The name of the new elastic cluster. This parameter is stored as a lowercase string. Constraints: Must contain from 1 to 63 letters, numbers, or hyphens. The first character must be a letter. Cannot end with a hyphen or contain two consecutive hyphens. Example: my-cluster
    /// </summary>
    [JsonPropertyName("clusterName")]
    public required string ClusterName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The authentication type used to determine where to fetch the password used for accessing the elastic cluster. Valid types are PLAIN_TEXT or SECRET_ARN.
    /// </summary>
    [JsonPropertyName("authType")]
    public required string AuthType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Amazon DocumentDB elastic clusters administrator. Constraints: Must be from 1 to 63 letters or numbers. The first character must be a letter. Cannot be a reserved word.
    /// </summary>
    [JsonPropertyName("adminUserName")]
    public required string AdminUserName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The password for the Amazon DocumentDB elastic clusters administrator. The password can contain any printable ASCII characters. Constraints: Must contain from 8 to 100 characters. Cannot contain a forward slash (/), double quote ("), or the "at" symbol (@).
    /// </summary>
    [JsonPropertyName("adminUserPassword")]
    public required string AdminUserPassword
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
    /// A list of EC2 VPC security groups to associate with the new elastic cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcSecurityGroupIds")]
    public IReadOnlyList<string>? VpcSecurityGroupIds { get; init; }

    /// <summary>
    /// The Amazon EC2 subnet IDs for the new elastic cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The KMS key identifier to use to encrypt the new elastic cluster. The KMS key identifier is the Amazon Resource Name (ARN) for the KMS encryption key. If you are creating a cluster using the same Amazon account that owns this KMS encryption key, you can use the KMS key alias instead of the ARN as the KMS encryption key. If an encryption key is not specified, Amazon DocumentDB uses the default encryption key that KMS creates for your account. Your account has a different default encryption key for each Amazon Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyId")]
    public string? KmsKeyId { get; init; }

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
    /// The tags to be assigned to the new elastic cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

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

    public virtual bool Equals(ClusterRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterName.ValueEquals(other.ClusterName)
            && AuthType.ValueEquals(other.AuthType)
            && AdminUserName.ValueEquals(other.AdminUserName)
            && AdminUserPassword.ValueEquals(other.AdminUserPassword)
            && ShardCapacity.ValueEquals(other.ShardCapacity)
            && ShardCount.ValueEquals(other.ShardCount)
            && VpcSecurityGroupIds.ValueEquals(other.VpcSecurityGroupIds)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && ClientToken.ValueEquals(other.ClientToken)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && Tags.ValueEquals(other.Tags)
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
        hash.AddValue(AuthType);
        hash.AddValue(AdminUserName);
        hash.AddValue(AdminUserPassword);
        hash.AddValue(ShardCapacity);
        hash.AddValue(ShardCount);
        hash.AddValue(VpcSecurityGroupIds);
        hash.AddValue(SubnetIds);
        hash.AddValue(KmsKeyId);
        hash.AddValue(ClientToken);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(Tags);
        hash.AddValue(BackupRetentionPeriod);
        hash.AddValue(PreferredBackupWindow);
        hash.AddValue(ShardInstanceCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
