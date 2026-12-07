using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.EventSubscriptionApi;

/// <summary>
/// The inputs of the ModifyEventSubscription operation.
/// </summary>
public sealed record ModifyEventSubscriptionRequest
{
    public required ActionModifyEventSubscriptionRequest Body { get; init; }
}
