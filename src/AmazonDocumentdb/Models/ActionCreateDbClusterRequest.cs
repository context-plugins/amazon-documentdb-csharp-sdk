using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ActionCreateDbClusterRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "CreateDBCluster";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2014-10-31";

    /// <summary>
    /// A list of Amazon EC2 Availability Zones that instances in the cluster can be created in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// The number of days for which automated backups are retained. You must specify a minimum value of 1. Default: 1 Constraints: Must be a value from 1 to 35.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupRetentionPeriod")]
    public int? BackupRetentionPeriod { get; init; }

    /// <summary>
    /// The cluster identifier. This parameter is stored as a lowercase string. Constraints: Must contain from 1 to 63 letters, numbers, or hyphens. The first character must be a letter. Cannot end with a hyphen or contain two consecutive hyphens. Example: my-cluster
    /// </summary>
    [JsonPropertyName("DBClusterIdentifier")]
    public required string DbClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the cluster parameter group to associate with this cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterParameterGroupName")]
    public string? DbClusterParameterGroupName { get; init; }

    /// <summary>
    /// A list of EC2 VPC security groups to associate with this cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSecurityGroupIds")]
    public IReadOnlyList<string>? VpcSecurityGroupIds { get; init; }

    /// <summary>
    /// A subnet group to associate with this cluster. Constraints: Must match the name of an existing DBSubnetGroup. Must not be default. Example: mySubnetgroup
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSubnetGroupName")]
    public string? DbSubnetGroupName { get; init; }

    /// <summary>
    /// The name of the database engine to be used for this cluster. Valid values: docdb
    /// </summary>
    [JsonPropertyName("Engine")]
    public required string Engine
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version number of the database engine to use. The --engine-version will default to the latest major engine version. For production workloads, we recommend explicitly declaring this parameter with the intended major engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The port number on which the instances in the cluster accept connections.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// The name of the master user for the cluster. Constraints: Must be from 1 to 63 letters or numbers. The first character must be a letter. Cannot be a reserved word for the chosen database engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUsername")]
    public string? MasterUsername { get; init; }

    /// <summary>
    /// The password for the master database user. This password can contain any printable ASCII character except forward slash (/), double quote ("), or the "at" symbol (@). Constraints: Must contain from 8 to 100 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUserPassword")]
    public string? MasterUserPassword { get; init; }

    /// <summary>
    /// The daily time range during which automated backups are created if automated backups are enabled using the BackupRetentionPeriod parameter. The default is a 30-minute window selected at random from an 8-hour block of time for each Amazon Web Services Region. Constraints: Must be in the format hh24:mi-hh24:mi. Must be in Universal Coordinated Time (UTC). Must not conflict with the preferred maintenance window. Must be at least 30 minutes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredBackupWindow")]
    public string? PreferredBackupWindow { get; init; }

    /// <summary>
    /// The weekly time range during which system maintenance can occur, in Universal Coordinated Time (UTC). Format: ddd:hh24:mi-ddd:hh24:mi The default is a 30-minute window selected at random from an 8-hour block of time for each Amazon Web Services Region, occurring on a random day of the week. Valid days: Mon, Tue, Wed, Thu, Fri, Sat, Sun Constraints: Minimum 30-minute window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    /// <summary>
    /// The tags to be assigned to the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Specifies whether the cluster is encrypted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageEncrypted")]
    public bool? StorageEncrypted { get; init; }

    /// <summary>
    /// The KMS key identifier for an encrypted cluster. The KMS key identifier is the Amazon Resource Name (ARN) for the KMS encryption key. If you are creating a cluster using the same Amazon Web Services account that owns the KMS encryption key that is used to encrypt the new cluster, you can use the KMS key alias instead of the ARN for the KMS encryption key. If an encryption key is not specified in KmsKeyId: If the StorageEncrypted parameter is true, Amazon DocumentDB uses your default encryption key. KMS creates the default encryption key for your Amazon Web Services account. Your Amazon Web Ser
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// Not currently supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreSignedUrl")]
    public string? PreSignedUrl { get; init; }

    /// <summary>
    /// A list of log types that need to be enabled for exporting to Amazon CloudWatch Logs. You can enable audit logs or profiler logs. For more information, see Auditing Amazon DocumentDB Events and Profiling Amazon DocumentDB Operations.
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
    /// The cluster identifier of the new global cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalClusterIdentifier")]
    public string? GlobalClusterIdentifier { get; init; }

    /// <summary>
    /// The storage type to associate with the DB cluster. For information on storage types for Amazon DocumentDB clusters, see Cluster storage configurations in the Amazon DocumentDB Developer Guide. Valid values for storage type - standard | iopt1 Default value is standard When you create an Amazon DocumentDB cluster with the storage type set to iopt1, the storage type is returned in the response. The storage type isn't returned when you set it to standard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public string? StorageType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessV2ScalingConfiguration")]
    public ServerlessV2ScalingConfiguration? ServerlessV2ScalingConfiguration { get; init; }

    /// <summary>
    /// Specifies whether to manage the master user password with Amazon Web Services Secrets Manager. Constraint: You can't manage the master user password with Amazon Web Services Secrets Manager if MasterUserPassword is specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManageMasterUserPassword")]
    public bool? ManageMasterUserPassword { get; init; }

    /// <summary>
    /// The Amazon Web Services KMS key identifier to encrypt a secret that is automatically generated and managed in Amazon Web Services Secrets Manager. This setting is valid only if the master user password is managed by Amazon DocumentDB in Amazon Web Services Secrets Manager for the DB cluster. The Amazon Web Services KMS key identifier is the key ARN, key ID, alias ARN, or alias name for the KMS key. To use a KMS key in a different Amazon Web Services account, specify the key ARN or alias ARN. If you don't specify MasterUserSecretKmsKeyId, then the aws/secretsmanager KMS key is used to encrypt t
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUserSecretKmsKeyId")]
    public string? MasterUserSecretKmsKeyId { get; init; }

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

    public virtual bool Equals(ActionCreateDbClusterRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && BackupRetentionPeriod.ValueEquals(other.BackupRetentionPeriod)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && DbClusterParameterGroupName.ValueEquals(other.DbClusterParameterGroupName)
            && VpcSecurityGroupIds.ValueEquals(other.VpcSecurityGroupIds)
            && DbSubnetGroupName.ValueEquals(other.DbSubnetGroupName)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && Port.ValueEquals(other.Port)
            && MasterUsername.ValueEquals(other.MasterUsername)
            && MasterUserPassword.ValueEquals(other.MasterUserPassword)
            && PreferredBackupWindow.ValueEquals(other.PreferredBackupWindow)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && Tags.ValueEquals(other.Tags)
            && StorageEncrypted.ValueEquals(other.StorageEncrypted)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && PreSignedUrl.ValueEquals(other.PreSignedUrl)
            && EnableCloudwatchLogsExports.ValueEquals(other.EnableCloudwatchLogsExports)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && GlobalClusterIdentifier.ValueEquals(other.GlobalClusterIdentifier)
            && StorageType.ValueEquals(other.StorageType)
            && ServerlessV2ScalingConfiguration.ValueEquals(other.ServerlessV2ScalingConfiguration)
            && ManageMasterUserPassword.ValueEquals(other.ManageMasterUserPassword)
            && MasterUserSecretKmsKeyId.ValueEquals(other.MasterUserSecretKmsKeyId)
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
        hash.AddValue(BackupRetentionPeriod);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(DbClusterParameterGroupName);
        hash.AddValue(VpcSecurityGroupIds);
        hash.AddValue(DbSubnetGroupName);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(Port);
        hash.AddValue(MasterUsername);
        hash.AddValue(MasterUserPassword);
        hash.AddValue(PreferredBackupWindow);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(Tags);
        hash.AddValue(StorageEncrypted);
        hash.AddValue(KmsKeyId);
        hash.AddValue(PreSignedUrl);
        hash.AddValue(EnableCloudwatchLogsExports);
        hash.AddValue(DeletionProtection);
        hash.AddValue(GlobalClusterIdentifier);
        hash.AddValue(StorageType);
        hash.AddValue(ServerlessV2ScalingConfiguration);
        hash.AddValue(ManageMasterUserPassword);
        hash.AddValue(MasterUserSecretKmsKeyId);
        hash.AddValue(NetworkType);
        hash.AddValue(CopyTagsToSnapshot);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
