using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record DbInstance
{
    /// <summary>
    /// Contains a user-provided database identifier. This identifier is the unique key that identifies an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBInstanceIdentifier")]
    public string? DbInstanceIdentifier { get; init; }

    /// <summary>
    /// Contains the name of the compute and memory capacity class of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBInstanceClass")]
    public string? DbInstanceClass { get; init; }

    /// <summary>
    /// Provides the name of the database engine to be used for this instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// Specifies the current state of this database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBInstanceStatus")]
    public string? DbInstanceStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoint")]
    public Endpoint? Endpoint { get; init; }

    /// <summary>
    /// Provides the date and time that the instance was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCreateTime")]
    public DateTimeOffset? InstanceCreateTime { get; init; }

    /// <summary>
    /// Specifies the daily time range during which automated backups are created if automated backups are enabled, as determined by the BackupRetentionPeriod.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredBackupWindow")]
    public string? PreferredBackupWindow { get; init; }

    /// <summary>
    /// Specifies the number of days for which automatic snapshots are retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupRetentionPeriod")]
    public int? BackupRetentionPeriod { get; init; }

    /// <summary>
    /// Provides a list of VPC security group elements that the instance belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSecurityGroups")]
    public IReadOnlyList<VpcSecurityGroupMembership>? VpcSecurityGroups { get; init; }

    /// <summary>
    /// Specifies the name of the Availability Zone that the instance is located in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSubnetGroup")]
    public DbSubnetGroup? DbSubnetGroup { get; init; }

    /// <summary>
    /// Specifies the weekly time range during which system maintenance can occur, in Universal Coordinated Time (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingModifiedValues")]
    public PendingModifiedValues? PendingModifiedValues { get; init; }

    /// <summary>
    /// Specifies the latest time to which a database can be restored with point-in-time restore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestRestorableTime")]
    public DateTimeOffset? LatestRestorableTime { get; init; }

    /// <summary>
    /// Indicates the database engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// Does not apply. This parameter does not apply to Amazon DocumentDB. Amazon DocumentDB does not perform minor version upgrades regardless of the value set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoMinorVersionUpgrade")]
    public bool? AutoMinorVersionUpgrade { get; init; }

    /// <summary>
    /// Not supported. Amazon DocumentDB does not currently support public endpoints. The value of PubliclyAccessible is always false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PubliclyAccessible")]
    public bool? PubliclyAccessible { get; init; }

    /// <summary>
    /// The status of a read replica. If the instance is not a read replica, this is blank.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusInfos")]
    public IReadOnlyList<DbInstanceStatusInfo>? StatusInfos { get; init; }

    /// <summary>
    /// Contains the name of the cluster that the instance is a member of if the instance is a member of a cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterIdentifier")]
    public string? DbClusterIdentifier { get; init; }

    /// <summary>
    /// Specifies whether or not the instance is encrypted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageEncrypted")]
    public bool? StorageEncrypted { get; init; }

    /// <summary>
    /// If StorageEncrypted is true, the KMS key identifier for the encrypted instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The Amazon Web Services Region-unique, immutable identifier for the instance. This identifier is found in CloudTrail log entries whenever the KMS key for the instance is accessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbiResourceId")]
    public string? DbiResourceId { get; init; }

    /// <summary>
    /// The identifier of the CA certificate for this DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CACertificateIdentifier")]
    public string? CaCertificateIdentifier { get; init; }

    /// <summary>
    /// A value that indicates whether to copy tags from the DB instance to snapshots of the DB instance. By default, tags are not copied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CopyTagsToSnapshot")]
    public bool? CopyTagsToSnapshot { get; init; }

    /// <summary>
    /// A value that specifies the order in which an Amazon DocumentDB replica is promoted to the primary instance after a failure of the existing primary instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PromotionTier")]
    public int? PromotionTier { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBInstanceArn")]
    public string? DbInstanceArn { get; init; }

    /// <summary>
    /// A list of log types that this instance is configured to export to CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnabledCloudwatchLogsExports")]
    public IReadOnlyList<string>? EnabledCloudwatchLogsExports { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateDetails")]
    public CertificateDetails? CertificateDetails { get; init; }

    /// <summary>
    /// Set to true if Amazon RDS Performance Insights is enabled for the DB instance, and otherwise false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformanceInsightsEnabled")]
    public bool? PerformanceInsightsEnabled { get; init; }

    /// <summary>
    /// The KMS key identifier for encryption of Performance Insights data. The KMS key ID is the Amazon Resource Name (ARN), KMS key identifier, or the KMS key alias for the KMS encryption key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformanceInsightsKMSKeyId")]
    public string? PerformanceInsightsKmsKeyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DbInstance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbInstanceIdentifier.ValueEquals(other.DbInstanceIdentifier)
            && DbInstanceClass.ValueEquals(other.DbInstanceClass)
            && Engine.ValueEquals(other.Engine)
            && DbInstanceStatus.ValueEquals(other.DbInstanceStatus)
            && Endpoint.ValueEquals(other.Endpoint)
            && InstanceCreateTime.ValueEquals(other.InstanceCreateTime)
            && PreferredBackupWindow.ValueEquals(other.PreferredBackupWindow)
            && BackupRetentionPeriod.ValueEquals(other.BackupRetentionPeriod)
            && VpcSecurityGroups.ValueEquals(other.VpcSecurityGroups)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && DbSubnetGroup.ValueEquals(other.DbSubnetGroup)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && PendingModifiedValues.ValueEquals(other.PendingModifiedValues)
            && LatestRestorableTime.ValueEquals(other.LatestRestorableTime)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && AutoMinorVersionUpgrade.ValueEquals(other.AutoMinorVersionUpgrade)
            && PubliclyAccessible.ValueEquals(other.PubliclyAccessible)
            && StatusInfos.ValueEquals(other.StatusInfos)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && StorageEncrypted.ValueEquals(other.StorageEncrypted)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && DbiResourceId.ValueEquals(other.DbiResourceId)
            && CaCertificateIdentifier.ValueEquals(other.CaCertificateIdentifier)
            && CopyTagsToSnapshot.ValueEquals(other.CopyTagsToSnapshot)
            && PromotionTier.ValueEquals(other.PromotionTier)
            && DbInstanceArn.ValueEquals(other.DbInstanceArn)
            && EnabledCloudwatchLogsExports.ValueEquals(other.EnabledCloudwatchLogsExports)
            && CertificateDetails.ValueEquals(other.CertificateDetails)
            && PerformanceInsightsEnabled.ValueEquals(other.PerformanceInsightsEnabled)
            && PerformanceInsightsKmsKeyId.ValueEquals(other.PerformanceInsightsKmsKeyId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbInstanceIdentifier);
        hash.AddValue(DbInstanceClass);
        hash.AddValue(Engine);
        hash.AddValue(DbInstanceStatus);
        hash.AddValue(Endpoint);
        hash.AddValue(InstanceCreateTime);
        hash.AddValue(PreferredBackupWindow);
        hash.AddValue(BackupRetentionPeriod);
        hash.AddValue(VpcSecurityGroups);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(DbSubnetGroup);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(PendingModifiedValues);
        hash.AddValue(LatestRestorableTime);
        hash.AddValue(EngineVersion);
        hash.AddValue(AutoMinorVersionUpgrade);
        hash.AddValue(PubliclyAccessible);
        hash.AddValue(StatusInfos);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(StorageEncrypted);
        hash.AddValue(KmsKeyId);
        hash.AddValue(DbiResourceId);
        hash.AddValue(CaCertificateIdentifier);
        hash.AddValue(CopyTagsToSnapshot);
        hash.AddValue(PromotionTier);
        hash.AddValue(DbInstanceArn);
        hash.AddValue(EnabledCloudwatchLogsExports);
        hash.AddValue(CertificateDetails);
        hash.AddValue(PerformanceInsightsEnabled);
        hash.AddValue(PerformanceInsightsKmsKeyId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
