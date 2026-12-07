using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record EventSubscription
{
    /// <summary>
    /// The Amazon Web Services customer account that is associated with the Amazon DocumentDB event notification subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerAwsId")]
    public string? CustomerAwsId { get; init; }

    /// <summary>
    /// The Amazon DocumentDB event notification subscription ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustSubscriptionId")]
    public string? CustSubscriptionId { get; init; }

    /// <summary>
    /// The topic ARN of the Amazon DocumentDB event notification subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnsTopicArn")]
    public string? SnsTopicArn { get; init; }

    /// <summary>
    /// The status of the Amazon DocumentDB event notification subscription. Constraints: Can be one of the following: creating, modifying, deleting, active, no-permission, topic-not-exist The no-permission status indicates that Amazon DocumentDB no longer has permission to post to the SNS topic. The topic-not-exist status indicates that the topic was deleted after the subscription was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The time at which the Amazon DocumentDB event notification subscription was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubscriptionCreationTime")]
    public string? SubscriptionCreationTime { get; init; }

    /// <summary>
    /// The source type for the Amazon DocumentDB event notification subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceType")]
    public string? SourceType { get; init; }

    /// <summary>
    /// A list of source IDs for the Amazon DocumentDB event notification subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceIdsList")]
    public IReadOnlyList<string>? SourceIdsList { get; init; }

    /// <summary>
    /// A list of event categories for the Amazon DocumentDB event notification subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventCategoriesList")]
    public IReadOnlyList<string>? EventCategoriesList { get; init; }

    /// <summary>
    /// A Boolean value indicating whether the subscription is enabled. A value of true indicates that the subscription is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the event subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventSubscriptionArn")]
    public string? EventSubscriptionArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventSubscription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CustomerAwsId.ValueEquals(other.CustomerAwsId)
            && CustSubscriptionId.ValueEquals(other.CustSubscriptionId)
            && SnsTopicArn.ValueEquals(other.SnsTopicArn)
            && Status.ValueEquals(other.Status)
            && SubscriptionCreationTime.ValueEquals(other.SubscriptionCreationTime)
            && SourceType.ValueEquals(other.SourceType)
            && SourceIdsList.ValueEquals(other.SourceIdsList)
            && EventCategoriesList.ValueEquals(other.EventCategoriesList)
            && Enabled.ValueEquals(other.Enabled)
            && EventSubscriptionArn.ValueEquals(other.EventSubscriptionArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CustomerAwsId);
        hash.AddValue(CustSubscriptionId);
        hash.AddValue(SnsTopicArn);
        hash.AddValue(Status);
        hash.AddValue(SubscriptionCreationTime);
        hash.AddValue(SourceType);
        hash.AddValue(SourceIdsList);
        hash.AddValue(EventCategoriesList);
        hash.AddValue(Enabled);
        hash.AddValue(EventSubscriptionArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
