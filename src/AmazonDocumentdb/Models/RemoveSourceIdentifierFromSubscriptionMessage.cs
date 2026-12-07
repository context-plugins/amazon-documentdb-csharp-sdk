using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record RemoveSourceIdentifierFromSubscriptionMessage
{
    /// <summary>
    /// The name of the Amazon DocumentDB event notification subscription that you want to remove a source identifier from.
    /// </summary>
    [JsonPropertyName("SubscriptionName")]
    public required string SubscriptionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source identifier to be removed from the subscription, such as the instance identifier for an instance, or the name of a security group.
    /// </summary>
    [JsonPropertyName("SourceIdentifier")]
    public required string SourceIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
