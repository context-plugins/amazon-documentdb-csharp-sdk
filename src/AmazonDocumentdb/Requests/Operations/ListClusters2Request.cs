namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the ListClusters2 operation.
/// </summary>
public sealed record ListClusters2Request
{
    /// <summary>
    /// A pagination token provided by a previous request. If this parameter is specified, the response includes only records beyond this token, up to the value specified by max-results. If there is no more data in the responce, the nextToken will not be returned.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of elastic cluster snapshot results to receive in the response.
    /// </summary>
    public int? MaxResults { get; init; }
}
