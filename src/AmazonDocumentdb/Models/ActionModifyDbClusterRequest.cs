using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ActionModifyDbClusterRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "ModifyDBCluster";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2014-10-31";

    /// <summary>
    /// The cluster identifier for the cluster that is being modified. This parameter is not case sensitive. Constraints: Must match the identifier of an existing DBCluster.
    /// </summary>
    [JsonPropertyName("DBClusterIdentifier")]
    public required string DbClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new cluster identifier for the cluster when renaming a cluster. This value is stored as a lowercase string. Constraints: Must contain from 1 to 63 letters, numbers, or hyphens. The first character must be a letter. Cannot end with a hyphen or contain two consecutive hyphens. Example: my-cluster2
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewDBClusterIdentifier")]
    public string? NewDbClusterIdentifier { get; init; }

    /// <summary>
    /// A value that specifies whether the changes in this request and any pending changes are asynchronously applied as soon as possible, regardless of the PreferredMaintenanceWindow setting for the cluster. If this parameter is set to false, changes to the cluster are applied during the next maintenance window. The ApplyImmediately parameter affects only the NewDBClusterIdentifier and MasterUserPassword values. If you set this parameter value to false, the changes to the NewDBClusterIdentifier and MasterUserPassword values are applied during the next maintenance window. All other changes are applied
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplyImmediately")]
    public bool? ApplyImmediately { get; init; }

    /// <summary>
    /// The number of days for which automated backups are retained. You must specify a minimum value of 1. Default: 1 Constraints: Must be a value from 1 to 35.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupRetentionPeriod")]
    public int? BackupRetentionPeriod { get; init; }

    /// <summary>
    /// The name of the cluster parameter group to use for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterParameterGroupName")]
    public string? DbClusterParameterGroupName { get; init; }

    /// <summary>
    /// A list of virtual private cloud (VPC) security groups that the cluster will belong to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSecurityGroupIds")]
    public IReadOnlyList<string>? VpcSecurityGroupIds { get; init; }

    /// <summary>
    /// The port number on which the cluster accepts connections. Constraints: Must be a value from 1150 to 65535. Default: The same port as the original cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// The password for the master database user. This password can contain any printable ASCII character except forward slash (/), double quote ("), or the "at" symbol (@). Constraints: Must contain from 8 to 100 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUserPassword")]
    public string? MasterUserPassword { get; init; }

    /// <summary>
    /// The daily time range during which automated backups are created if automated backups are enabled, using the BackupRetentionPeriod parameter. The default is a 30-minute window selected at random from an 8-hour block of time for each Amazon Web Services Region. Constraints: Must be in the format hh24:mi-hh24:mi. Must be in Universal Coordinated Time (UTC). Must not conflict with the preferred maintenance window. Must be at least 30 minutes.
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudwatchLogsExportConfiguration")]
    public CloudwatchLogsExportConfiguration? CloudwatchLogsExportConfiguration { get; init; }

    /// <summary>
    /// The version number of the database engine to which you want to upgrade. Changing this parameter results in an outage. The change is applied during the next maintenance window unless ApplyImmediately is enabled. To list all of the available engine versions for Amazon DocumentDB use the following command: aws docdb describe-db-engine-versions --engine docdb --query "DBEngineVersions[].EngineVersion"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// A value that indicates whether major version upgrades are allowed. Constraints: You must allow major version upgrades when specifying a value for the EngineVersion parameter that is a different major version than the cluster's current version. Since some parameters are version specific, changing them requires executing a new ModifyDBCluster API call after the in-place MVU completes. Performing an MVU directly impacts the following parameters: MasterUserPassword NewDBClusterIdentifier VpcSecurityGroupIds Port
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowMajorVersionUpgrade")]
    public bool? AllowMajorVersionUpgrade { get; init; }

    /// <summary>
    /// Specifies whether this cluster can be deleted. If DeletionProtection is enabled, the cluster cannot be deleted unless it is modified and DeletionProtection is disabled. DeletionProtection protects clusters from being accidentally deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtection")]
    public bool? DeletionProtection { get; init; }

    /// <summary>
    /// The storage type to associate with the DB cluster. For information on storage types for Amazon DocumentDB clusters, see Cluster storage configurations in the Amazon DocumentDB Developer Guide. Valid values for storage type - standard | iopt1 Default value is standard
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public string? StorageType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessV2ScalingConfiguration")]
    public ServerlessV2ScalingConfiguration? ServerlessV2ScalingConfiguration { get; init; }

    /// <summary>
    /// Specifies whether to manage the master user password with Amazon Web Services Secrets Manager. If the cluster doesn't manage the master user password with Amazon Web Services Secrets Manager, you can turn on this management. In this case, you can't specify MasterUserPassword. If the cluster already manages the master user password with Amazon Web Services Secrets Manager, and you specify that the master user password is not managed with Amazon Web Services Secrets Manager, then you must specify MasterUserPassword. In this case, Amazon DocumentDB deletes the secret and uses the new password for
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManageMasterUserPassword")]
    public bool? ManageMasterUserPassword { get; init; }

    /// <summary>
    /// The Amazon Web Services KMS key identifier to encrypt a secret that is automatically generated and managed in Amazon Web Services Secrets Manager. This setting is valid only if both of the following conditions are met: The cluster doesn't manage the master user password in Amazon Web Services Secrets Manager. If the cluster already manages the master user password in Amazon Web Services Secrets Manager, you can't change the KMS key that is used to encrypt the secret. You are enabling ManageMasterUserPassword to manage the master user password in Amazon Web Services Secrets Manager. If you are
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUserSecretKmsKeyId")]
    public string? MasterUserSecretKmsKeyId { get; init; }

    /// <summary>
    /// Specifies whether to rotate the secret managed by Amazon Web Services Secrets Manager for the master user password. This setting is valid only if the master user password is managed by Amazon DocumentDB in Amazon Web Services Secrets Manager for the cluster. The secret value contains the updated password. Constraint: You must apply the change immediately when rotating the master user password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RotateMasterUserPassword")]
    public bool? RotateMasterUserPassword { get; init; }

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

    public virtual bool Equals(ActionModifyDbClusterRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && NewDbClusterIdentifier.ValueEquals(other.NewDbClusterIdentifier)
            && ApplyImmediately.ValueEquals(other.ApplyImmediately)
            && BackupRetentionPeriod.ValueEquals(other.BackupRetentionPeriod)
            && DbClusterParameterGroupName.ValueEquals(other.DbClusterParameterGroupName)
            && VpcSecurityGroupIds.ValueEquals(other.VpcSecurityGroupIds)
            && Port.ValueEquals(other.Port)
            && MasterUserPassword.ValueEquals(other.MasterUserPassword)
            && PreferredBackupWindow.ValueEquals(other.PreferredBackupWindow)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && CloudwatchLogsExportConfiguration.ValueEquals(other.CloudwatchLogsExportConfiguration)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && AllowMajorVersionUpgrade.ValueEquals(other.AllowMajorVersionUpgrade)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && StorageType.ValueEquals(other.StorageType)
            && ServerlessV2ScalingConfiguration.ValueEquals(other.ServerlessV2ScalingConfiguration)
            && ManageMasterUserPassword.ValueEquals(other.ManageMasterUserPassword)
            && MasterUserSecretKmsKeyId.ValueEquals(other.MasterUserSecretKmsKeyId)
            && RotateMasterUserPassword.ValueEquals(other.RotateMasterUserPassword)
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
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(NewDbClusterIdentifier);
        hash.AddValue(ApplyImmediately);
        hash.AddValue(BackupRetentionPeriod);
        hash.AddValue(DbClusterParameterGroupName);
        hash.AddValue(VpcSecurityGroupIds);
        hash.AddValue(Port);
        hash.AddValue(MasterUserPassword);
        hash.AddValue(PreferredBackupWindow);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(CloudwatchLogsExportConfiguration);
        hash.AddValue(EngineVersion);
        hash.AddValue(AllowMajorVersionUpgrade);
        hash.AddValue(DeletionProtection);
        hash.AddValue(StorageType);
        hash.AddValue(ServerlessV2ScalingConfiguration);
        hash.AddValue(ManageMasterUserPassword);
        hash.AddValue(MasterUserSecretKmsKeyId);
        hash.AddValue(RotateMasterUserPassword);
        hash.AddValue(NetworkType);
        hash.AddValue(CopyTagsToSnapshot);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
