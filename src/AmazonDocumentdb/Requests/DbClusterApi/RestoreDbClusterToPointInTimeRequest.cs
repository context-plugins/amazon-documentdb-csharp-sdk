using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbClusterApi;

/// <summary>
/// The inputs of the RestoreDbClusterToPointInTime operation.
/// </summary>
public sealed record RestoreDbClusterToPointInTimeRequest
{
    public required ActionRestoreDbClusterToPointInTimeRequest Body { get; init; }
}
