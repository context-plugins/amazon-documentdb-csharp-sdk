using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ClusterSnapshot
{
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
    /// The time when the elastic cluster snapshot was created in Universal Coordinated Time (UTC).
    /// </summary>
    [JsonPropertyName("snapshotCreationTime")]
    public required string SnapshotCreationTime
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
    /// The time when the elastic cluster was created in Universal Coordinated Time (UTC).
    /// </summary>
    [JsonPropertyName("clusterCreationTime")]
    public required string ClusterCreationTime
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
    /// A list of EC2 VPC security groups to associate with the elastic cluster.
    /// </summary>
    [JsonPropertyName("vpcSecurityGroupIds")]
    public required IReadOnlyList<string> VpcSecurityGroupIds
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
    /// The KMS key identifier is the Amazon Resource Name (ARN) for the KMS encryption key. If you are creating a cluster using the same Amazon account that owns this KMS encryption key, you can use the KMS key alias instead of the ARN as the KMS encryption key. If an encryption key is not specified here, Amazon DocumentDB uses the default encryption key that KMS creates for your account. Your account has a different default encryption key for each Amazon Region.
    /// </summary>
    [JsonPropertyName("kmsKeyId")]
    public required string KmsKeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of cluster snapshots to be returned. You can specify one of the following values: automated - Return all cluster snapshots that Amazon DocumentDB has automatically created for your Amazon Web Services account. manual - Return all cluster snapshots that you have manually created for your Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshotType")]
    public string? SnapshotType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClusterSnapshot? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubnetIds.ValueEquals(other.SubnetIds)
            && SnapshotName.ValueEquals(other.SnapshotName)
            && SnapshotArn.ValueEquals(other.SnapshotArn)
            && SnapshotCreationTime.ValueEquals(other.SnapshotCreationTime)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && ClusterCreationTime.ValueEquals(other.ClusterCreationTime)
            && Status.ValueEquals(other.Status)
            && VpcSecurityGroupIds.ValueEquals(other.VpcSecurityGroupIds)
            && AdminUserName.ValueEquals(other.AdminUserName)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && SnapshotType.ValueEquals(other.SnapshotType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubnetIds);
        hash.AddValue(SnapshotName);
        hash.AddValue(SnapshotArn);
        hash.AddValue(SnapshotCreationTime);
        hash.AddValue(ClusterArn);
        hash.AddValue(ClusterCreationTime);
        hash.AddValue(Status);
        hash.AddValue(VpcSecurityGroupIds);
        hash.AddValue(AdminUserName);
        hash.AddValue(KmsKeyId);
        hash.AddValue(SnapshotType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
