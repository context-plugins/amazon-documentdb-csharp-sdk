using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record EngineDefaults
{
    /// <summary>
    /// The name of the cluster parameter group family to return the engine parameter information for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBParameterGroupFamily")]
    public string? DbParameterGroupFamily { get; init; }

    /// <summary>
    /// An optional pagination token provided by a previous request. If this parameter is specified, the response includes only records beyond the marker, up to the value specified by MaxRecords.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    /// <summary>
    /// The parameters of a particular cluster parameter group family.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Parameters")]
    public IReadOnlyList<Parameter>? Parameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EngineDefaults? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbParameterGroupFamily.ValueEquals(other.DbParameterGroupFamily)
            && Marker.ValueEquals(other.Marker)
            && Parameters.ValueEquals(other.Parameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbParameterGroupFamily);
        hash.AddValue(Marker);
        hash.AddValue(Parameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
