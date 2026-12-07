using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record DbParameterGroupAlreadyExistsFaultError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
