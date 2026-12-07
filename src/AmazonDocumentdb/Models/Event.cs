using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;
using AmazonDocumentdb.Models.Enums;

namespace AmazonDocumentdb.Models;

public record Event
{
    /// <summary>
    /// Provides the identifier for the source of the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceIdentifier")]
    public string? SourceIdentifier { get; init; }

    /// <summary>
    /// Specifies the source type for this event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceType")]
    public SourceTypeEvent? SourceType { get; init; }

    /// <summary>
    /// Provides the text of this event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    /// <summary>
    /// Specifies the category for the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventCategories")]
    public IReadOnlyList<string>? EventCategories { get; init; }

    /// <summary>
    /// Specifies the date and time of the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Date")]
    public DateTimeOffset? Date { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceArn")]
    public string? SourceArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Event? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceIdentifier.ValueEquals(other.SourceIdentifier)
            && SourceType.ValueEquals(other.SourceType)
            && Message.ValueEquals(other.Message)
            && EventCategories.ValueEquals(other.EventCategories)
            && Date.ValueEquals(other.Date)
            && SourceArn.ValueEquals(other.SourceArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceIdentifier);
        hash.AddValue(SourceType);
        hash.AddValue(Message);
        hash.AddValue(EventCategories);
        hash.AddValue(Date);
        hash.AddValue(SourceArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
