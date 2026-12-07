using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.TagApi;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    /// <summary>
    /// The ARN identifier of the elastic cluster resource.
    /// </summary>
    public required string ResourceArn { get; init; }

    public TagsRequest? Body { get; init; }
}
