using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.TagApi;

/// <summary>
/// The inputs of the AddTagsToResource operation.
/// </summary>
public sealed record AddTagsToResourceRequest
{
    public required ActionAddTagsToResourceRequest Body { get; init; }
}
