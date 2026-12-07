using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.EventSubscriptionApi;

/// <summary>
/// The inputs of the CreateEventSubscription operation.
/// </summary>
public sealed record CreateEventSubscriptionRequest
{
    public required ActionCreateEventSubscriptionRequest Body { get; init; }
}
