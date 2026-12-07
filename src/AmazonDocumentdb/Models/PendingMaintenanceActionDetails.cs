using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record PendingMaintenanceActionDetails
{
    /// <summary>
    /// Displays the specific action of a pending maintenance action.
    /// </summary>
    [JsonPropertyName("action")]
    public required string Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Displays the date of the maintenance window when the action is applied. The maintenance action is applied to the resource during its first maintenance window after this date. If this date is specified, any NEXT_MAINTENANCE optInType requests are ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoAppliedAfterDate")]
    public string? AutoAppliedAfterDate { get; init; }

    /// <summary>
    /// Displays the date when the maintenance action is automatically applied. The maintenance action is applied to the resource on this date regardless of the maintenance window for the resource. If this date is specified, any IMMEDIATE optInType requests are ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forcedApplyDate")]
    public string? ForcedApplyDate { get; init; }

    /// <summary>
    /// Displays the type of optInType request that has been received for the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optInStatus")]
    public string? OptInStatus { get; init; }

    /// <summary>
    /// Displays the effective date when the pending maintenance action is applied to the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentApplyDate")]
    public string? CurrentApplyDate { get; init; }

    /// <summary>
    /// Displays a description providing more detail about the maintenance action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
