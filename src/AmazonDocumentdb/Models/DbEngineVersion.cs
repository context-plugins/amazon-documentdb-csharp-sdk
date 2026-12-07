using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record DbEngineVersion
{
    /// <summary>
    /// The name of the database engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The version number of the database engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The name of the parameter group family for the database engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBParameterGroupFamily")]
    public string? DbParameterGroupFamily { get; init; }

    /// <summary>
    /// The description of the database engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBEngineDescription")]
    public string? DbEngineDescription { get; init; }

    /// <summary>
    /// The description of the database engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBEngineVersionDescription")]
    public string? DbEngineVersionDescription { get; init; }

    /// <summary>
    /// A list of engine versions that this database engine version can be upgraded to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidUpgradeTarget")]
    public IReadOnlyList<UpgradeTarget>? ValidUpgradeTarget { get; init; }

    /// <summary>
    /// The types of logs that the database engine has available for export to Amazon CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportableLogTypes")]
    public IReadOnlyList<string>? ExportableLogTypes { get; init; }

    /// <summary>
    /// A value that indicates whether the engine version supports exporting the log types specified by ExportableLogTypes to CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportsLogExportsToCloudwatchLogs")]
    public bool? SupportsLogExportsToCloudwatchLogs { get; init; }

    /// <summary>
    /// A list of the supported CA certificate identifiers. For more information, see Updating Your Amazon DocumentDB TLS Certificates and Encrypting Data in Transit in the Amazon DocumentDB Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedCACertificateIdentifiers")]
    public IReadOnlyList<string>? SupportedCaCertificateIdentifiers { get; init; }

    /// <summary>
    /// Indicates whether the engine version supports rotating the server certificate without rebooting the DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportsCertificateRotationWithoutRestart")]
    public bool? SupportsCertificateRotationWithoutRestart { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessV2FeaturesSupport")]
    public ServerlessV2FeaturesSupport? ServerlessV2FeaturesSupport { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DbEngineVersion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && DbParameterGroupFamily.ValueEquals(other.DbParameterGroupFamily)
            && DbEngineDescription.ValueEquals(other.DbEngineDescription)
            && DbEngineVersionDescription.ValueEquals(other.DbEngineVersionDescription)
            && ValidUpgradeTarget.ValueEquals(other.ValidUpgradeTarget)
            && ExportableLogTypes.ValueEquals(other.ExportableLogTypes)
            && SupportsLogExportsToCloudwatchLogs.ValueEquals(other.SupportsLogExportsToCloudwatchLogs)
            && SupportedCaCertificateIdentifiers.ValueEquals(other.SupportedCaCertificateIdentifiers)
            && SupportsCertificateRotationWithoutRestart.ValueEquals(other.SupportsCertificateRotationWithoutRestart)
            && ServerlessV2FeaturesSupport.ValueEquals(other.ServerlessV2FeaturesSupport)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(DbParameterGroupFamily);
        hash.AddValue(DbEngineDescription);
        hash.AddValue(DbEngineVersionDescription);
        hash.AddValue(ValidUpgradeTarget);
        hash.AddValue(ExportableLogTypes);
        hash.AddValue(SupportsLogExportsToCloudwatchLogs);
        hash.AddValue(SupportedCaCertificateIdentifiers);
        hash.AddValue(SupportsCertificateRotationWithoutRestart);
        hash.AddValue(ServerlessV2FeaturesSupport);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
