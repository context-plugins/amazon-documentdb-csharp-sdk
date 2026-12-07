using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record PendingModifiedValues
{
    /// <summary>
    /// Contains the new DBInstanceClass for the instance that will be applied or is currently being applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBInstanceClass")]
    public string? DbInstanceClass { get; init; }

    /// <summary>
    /// Contains the new AllocatedStorage size for then instance that will be applied or is currently being applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocatedStorage")]
    public int? AllocatedStorage { get; init; }

    /// <summary>
    /// Contains the pending or currently in-progress change of the master credentials for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUserPassword")]
    public string? MasterUserPassword { get; init; }

    /// <summary>
    /// Specifies the pending port for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// Specifies the pending number of days for which automated backups are retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupRetentionPeriod")]
    public int? BackupRetentionPeriod { get; init; }

    /// <summary>
    /// Indicates that the Single-AZ instance is to change to a Multi-AZ deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiAZ")]
    public bool? MultiAz { get; init; }

    /// <summary>
    /// Indicates the database engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The license model for the instance. Valid values: license-included, bring-your-own-license, general-public-license
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LicenseModel")]
    public string? LicenseModel { get; init; }

    /// <summary>
    /// Specifies the new Provisioned IOPS value for the instance that will be applied or is currently being applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Iops")]
    public int? Iops { get; init; }

    /// <summary>
    /// Contains the new DBInstanceIdentifier for the instance that will be applied or is currently being applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBInstanceIdentifier")]
    public string? DbInstanceIdentifier { get; init; }

    /// <summary>
    /// Specifies the storage type to be associated with the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public string? StorageType { get; init; }

    /// <summary>
    /// Specifies the identifier of the certificate authority (CA) certificate for the DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CACertificateIdentifier")]
    public string? CaCertificateIdentifier { get; init; }

    /// <summary>
    /// The new subnet group for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSubnetGroupName")]
    public string? DbSubnetGroupName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingCloudwatchLogsExports")]
    public PendingCloudwatchLogsExports? PendingCloudwatchLogsExports { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
