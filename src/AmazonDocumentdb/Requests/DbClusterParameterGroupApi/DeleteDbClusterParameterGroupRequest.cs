using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbClusterParameterGroupApi;

/// <summary>
/// The inputs of the DeleteDbClusterParameterGroup operation.
/// </summary>
public sealed record DeleteDbClusterParameterGroupRequest
{
    public required ActionDeleteDbClusterParameterGroupRequest Body { get; init; }
}
