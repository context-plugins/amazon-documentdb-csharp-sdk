using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ClusterSnapshotRestoreRequest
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
    /// The KMS key identifier to use to encrypt the new Amazon DocumentDB elastic clusters cluster. The KMS key identifier is the Amazon Resource Name (ARN) for the KMS encryption key. If you are creating a cluster using the same Amazon account that owns this KMS encryption key, you can use the KMS key alias instead of the ARN as the KMS encryption key. If an encryption key is not specified here, Amazon DocumentDB uses the default encryption key that KMS creates for your account. Your account has a different default encryption key for each Amazon Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// A list of the tag names to be assigned to the restored elastic cluster, in the form of an array of key-value pairs in which the key is the tag name and the value is the key value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The capacity of each shard in the new restored elastic cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shardCapacity")]
    public int? ShardCapacity { get; init; }

    /// <summary>
    /// The number of replica instances applying to all shards in the elastic cluster. A shardInstanceCount value of 1 means there is one writer instance, and any additional instances are replicas that can be used for reads and to improve availability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shardInstanceCount")]
    public int? ShardInstanceCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClusterSnapshotRestoreRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterName.ValueEquals(other.ClusterName)
            && VpcSecurityGroupIds.ValueEquals(other.VpcSecurityGroupIds)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && Tags.ValueEquals(other.Tags)
            && ShardCapacity.ValueEquals(other.ShardCapacity)
            && ShardInstanceCount.ValueEquals(other.ShardInstanceCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterName);
        hash.AddValue(VpcSecurityGroupIds);
        hash.AddValue(SubnetIds);
        hash.AddValue(KmsKeyId);
        hash.AddValue(Tags);
        hash.AddValue(ShardCapacity);
        hash.AddValue(ShardInstanceCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
