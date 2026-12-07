using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ResourcePendingMaintenanceActions
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource that has pending maintenance actions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIdentifier")]
    public string? ResourceIdentifier { get; init; }

    /// <summary>
    /// A list that provides details about the pending maintenance actions for the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingMaintenanceActionDetails")]
    public IReadOnlyList<PendingMaintenanceAction>? PendingMaintenanceActionDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResourcePendingMaintenanceActions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceIdentifier.ValueEquals(other.ResourceIdentifier)
            && PendingMaintenanceActionDetails.ValueEquals(other.PendingMaintenanceActionDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceIdentifier);
        hash.AddValue(PendingMaintenanceActionDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
