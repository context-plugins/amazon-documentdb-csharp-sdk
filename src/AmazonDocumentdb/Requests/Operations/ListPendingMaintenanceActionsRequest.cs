namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the ListPendingMaintenanceActions operation.
/// </summary>
public sealed record ListPendingMaintenanceActionsRequest
{
    /// <summary>
    /// An optional pagination token provided by a previous request. If this parameter is specified, the response includes only records beyond the marker, up to the value specified by maxResults.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to include in the response. If more records exist than the specified maxResults value, a pagination token (marker) is included in the response so that the remaining results can be retrieved.
    /// </summary>
    public int? MaxResults { get; init; }
}
