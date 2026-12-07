using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.TagApi;

/// <summary>
/// The inputs of the RemoveTagsFromResource operation.
/// </summary>
public sealed record RemoveTagsFromResourceRequest
{
    public required ActionRemoveTagsFromResourceRequest Body { get; init; }
}
