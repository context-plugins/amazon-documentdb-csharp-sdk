using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.AmazonDocumentdbApi;

/// <summary>
/// The inputs of the CreateDbCluster operation.
/// </summary>
public sealed record CreateDbClusterRequest
{
    public required ActionCreateDbClusterRequest Body { get; init; }
}
