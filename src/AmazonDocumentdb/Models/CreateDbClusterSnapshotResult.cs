using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record CreateDbClusterSnapshotResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterSnapshot")]
    public DbClusterSnapshot? DbClusterSnapshot { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
