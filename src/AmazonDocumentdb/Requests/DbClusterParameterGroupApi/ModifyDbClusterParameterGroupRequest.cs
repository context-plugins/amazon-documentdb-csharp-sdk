using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbClusterParameterGroupApi;

/// <summary>
/// The inputs of the ModifyDbClusterParameterGroup operation.
/// </summary>
public sealed record ModifyDbClusterParameterGroupRequest
{
    public required ActionModifyDbClusterParameterGroupRequest Body { get; init; }
}
