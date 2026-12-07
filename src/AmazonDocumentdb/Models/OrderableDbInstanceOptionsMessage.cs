using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record OrderableDbInstanceOptionsMessage
{
    /// <summary>
    /// The options that are available for a particular orderable instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderableDBInstanceOptions")]
    public IReadOnlyList<OrderableDbInstanceOption>? OrderableDbInstanceOptions { get; init; }

    /// <summary>
    /// An optional pagination token provided by a previous request. If this parameter is specified, the response includes only records beyond the marker, up to the value specified by MaxRecords.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrderableDbInstanceOptionsMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrderableDbInstanceOptions.ValueEquals(other.OrderableDbInstanceOptions)
            && Marker.ValueEquals(other.Marker)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrderableDbInstanceOptions);
        hash.AddValue(Marker);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
