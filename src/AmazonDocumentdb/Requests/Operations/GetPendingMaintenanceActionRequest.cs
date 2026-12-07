namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the GetPendingMaintenanceAction operation.
/// </summary>
public sealed record GetPendingMaintenanceActionRequest
{
    /// <summary>
    /// Retrieves pending maintenance actions for a specific Amazon Resource Name (ARN).
    /// </summary>
    public required string ResourceArn { get; init; }
}
