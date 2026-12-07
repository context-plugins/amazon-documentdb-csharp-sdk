using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record CloudwatchLogsExportConfiguration
{
    /// <summary>
    /// The list of log types to enable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableLogTypes")]
    public IReadOnlyList<string>? EnableLogTypes { get; init; }

    /// <summary>
    /// The list of log types to disable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableLogTypes")]
    public IReadOnlyList<string>? DisableLogTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CloudwatchLogsExportConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EnableLogTypes.ValueEquals(other.EnableLogTypes)
            && DisableLogTypes.ValueEquals(other.DisableLogTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EnableLogTypes);
        hash.AddValue(DisableLogTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
