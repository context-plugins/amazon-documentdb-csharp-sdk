using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.AmazonDocumentdbApi;

/// <summary>
/// The inputs of the DeleteDbCluster operation.
/// </summary>
public sealed record DeleteDbClusterRequest
{
    public required ActionDeleteDbClusterRequest Body { get; init; }
}
