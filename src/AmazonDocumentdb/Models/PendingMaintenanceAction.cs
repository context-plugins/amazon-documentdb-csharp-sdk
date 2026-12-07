using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record PendingMaintenanceAction
{
    /// <summary>
    /// The type of pending maintenance action that is available for the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public string? Action { get; init; }

    /// <summary>
    /// The date of the maintenance window when the action is applied. The maintenance action is applied to the resource during its first maintenance window after this date. If this date is specified, any next-maintenance opt-in requests are ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoAppliedAfterDate")]
    public DateTimeOffset? AutoAppliedAfterDate { get; init; }

    /// <summary>
    /// The date when the maintenance action is automatically applied. The maintenance action is applied to the resource on this date regardless of the maintenance window for the resource. If this date is specified, any immediate opt-in requests are ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForcedApplyDate")]
    public DateTimeOffset? ForcedApplyDate { get; init; }

    /// <summary>
    /// Indicates the type of opt-in request that has been received for the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OptInStatus")]
    public string? OptInStatus { get; init; }

    /// <summary>
    /// The effective date when the pending maintenance action is applied to the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentApplyDate")]
    public DateTimeOffset? CurrentApplyDate { get; init; }

    /// <summary>
    /// A description providing more detail about the maintenance action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
