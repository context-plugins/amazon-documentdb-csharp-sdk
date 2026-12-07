namespace AmazonDocumentdb.Requests.TagApi;

/// <summary>
/// The inputs of the ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApi operation.
/// </summary>
public sealed record ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiRequest
{
    /// <summary>
    /// The ARN identifier of the elastic cluster resource.
    /// </summary>
    public required string ResourceArn { get; init; }
}
