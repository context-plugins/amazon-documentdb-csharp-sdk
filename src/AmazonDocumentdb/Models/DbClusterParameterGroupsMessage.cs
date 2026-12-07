using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record DbClusterParameterGroupsMessage
{
    /// <summary>
    /// An optional pagination token provided by a previous request. If this parameter is specified, the response includes only records beyond the marker, up to the value specified by MaxRecords.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    /// <summary>
    /// A list of cluster parameter groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterParameterGroups")]
    public IReadOnlyList<DbClusterParameterGroup>? DbClusterParameterGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DbClusterParameterGroupsMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Marker.ValueEquals(other.Marker)
            && DbClusterParameterGroups.ValueEquals(other.DbClusterParameterGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Marker);
        hash.AddValue(DbClusterParameterGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
