using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ActionFailoverDbClusterRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "FailoverDBCluster";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2014-10-31";

    /// <summary>
    /// A cluster identifier to force a failover for. This parameter is not case sensitive. Constraints: Must match the identifier of an existing DBCluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterIdentifier")]
    public string? DbClusterIdentifier { get; init; }

    /// <summary>
    /// The name of the instance to promote to the primary instance. You must specify the instance identifier for an Amazon DocumentDB replica in the cluster. For example, mydbcluster-replica1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetDBInstanceIdentifier")]
    public string? TargetDbInstanceIdentifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
