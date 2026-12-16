using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ActionDescribeDbEngineVersionsRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "DescribeDBEngineVersions";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2014-10-31";

    /// <summary>
    /// The database engine to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The database engine version to return. Example: 3.6.0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The name of a specific parameter group family to return details for. Constraints: If provided, must match an existing DBParameterGroupFamily.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBParameterGroupFamily")]
    public string? DbParameterGroupFamily { get; init; }

    /// <summary>
    /// This parameter is not currently supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Filters")]
    public IReadOnlyList<Filter>? Filters { get; init; }

    /// <summary>
    /// The maximum number of records to include in the response. If more records exist than the specified MaxRecords value, a pagination token (marker) is included in the response so that the remaining results can be retrieved. Default: 100 Constraints: Minimum 20, maximum 100.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxRecords")]
    public int? MaxRecords { get; init; }

    /// <summary>
    /// An optional pagination token provided by a previous request. If this parameter is specified, the response includes only records beyond the marker, up to the value specified by MaxRecords.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    /// <summary>
    /// Indicates that only the default version of the specified engine or engine and major version combination is returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultOnly")]
    public bool? DefaultOnly { get; init; }

    /// <summary>
    /// If this parameter is specified and the requested engine supports the CharacterSetName parameter for CreateDBInstance, the response includes a list of supported character sets for each engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ListSupportedCharacterSets")]
    public bool? ListSupportedCharacterSets { get; init; }

    /// <summary>
    /// If this parameter is specified and the requested engine supports the TimeZone parameter for CreateDBInstance, the response includes a list of supported time zones for each engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ListSupportedTimezones")]
    public bool? ListSupportedTimezones { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionDescribeDbEngineVersionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && DbParameterGroupFamily.ValueEquals(other.DbParameterGroupFamily)
            && Filters.ValueEquals(other.Filters)
            && MaxRecords.ValueEquals(other.MaxRecords)
            && Marker.ValueEquals(other.Marker)
            && DefaultOnly.ValueEquals(other.DefaultOnly)
            && ListSupportedCharacterSets.ValueEquals(other.ListSupportedCharacterSets)
            && ListSupportedTimezones.ValueEquals(other.ListSupportedTimezones)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(DbParameterGroupFamily);
        hash.AddValue(Filters);
        hash.AddValue(MaxRecords);
        hash.AddValue(Marker);
        hash.AddValue(DefaultOnly);
        hash.AddValue(ListSupportedCharacterSets);
        hash.AddValue(ListSupportedTimezones);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
