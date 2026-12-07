using System.Collections.Generic;

namespace AmazonDocumentdb.Requests.TagApi;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The ARN identifier of the elastic cluster resource.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The tag keys to be removed from the elastic cluster resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
