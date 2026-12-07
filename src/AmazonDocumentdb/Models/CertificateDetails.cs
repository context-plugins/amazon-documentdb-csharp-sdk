using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record CertificateDetails
{
    /// <summary>
    /// The CA identifier of the CA certificate used for the DB instance's server certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CAIdentifier")]
    public string? CaIdentifier { get; init; }

    /// <summary>
    /// The expiration date of the DB instance’s server certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidTill")]
    public DateTimeOffset? ValidTill { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
