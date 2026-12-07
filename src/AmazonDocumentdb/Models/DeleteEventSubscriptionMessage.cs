using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record DeleteEventSubscriptionMessage
{
    /// <summary>
    /// The name of the Amazon DocumentDB event notification subscription that you want to delete.
    /// </summary>
    [JsonPropertyName("SubscriptionName")]
    public required string SubscriptionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
