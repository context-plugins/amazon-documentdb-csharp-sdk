using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbClusterParameterGroupApi;

/// <summary>
/// The inputs of the CreateDbClusterParameterGroup operation.
/// </summary>
public sealed record CreateDbClusterParameterGroupRequest
{
    public required ActionCreateDbClusterParameterGroupRequest Body { get; init; }
}
