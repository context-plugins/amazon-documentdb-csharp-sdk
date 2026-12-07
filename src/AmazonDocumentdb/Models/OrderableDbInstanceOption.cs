using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record OrderableDbInstanceOption
{
    /// <summary>
    /// The engine type of an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The engine version of an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The instance class for an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBInstanceClass")]
    public string? DbInstanceClass { get; init; }

    /// <summary>
    /// The license model for an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LicenseModel")]
    public string? LicenseModel { get; init; }

    /// <summary>
    /// A list of Availability Zones for an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<AvailabilityZone>? AvailabilityZones { get; init; }

    /// <summary>
    /// Indicates whether an instance is in a virtual private cloud (VPC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Vpc")]
    public bool? Vpc { get; init; }

    /// <summary>
    /// The storage type to associate with the DB cluster
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public string? StorageType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrderableDbInstanceOption? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && DbInstanceClass.ValueEquals(other.DbInstanceClass)
            && LicenseModel.ValueEquals(other.LicenseModel)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && Vpc.ValueEquals(other.Vpc)
            && StorageType.ValueEquals(other.StorageType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(DbInstanceClass);
        hash.AddValue(LicenseModel);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(Vpc);
        hash.AddValue(StorageType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
