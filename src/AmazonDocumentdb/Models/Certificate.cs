using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record Certificate
{
    /// <summary>
    /// The unique key that identifies a certificate. Example: rds-ca-2019
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateIdentifier")]
    public string? CertificateIdentifier { get; init; }

    /// <summary>
    /// The type of the certificate. Example: CA
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateType")]
    public string? CertificateType { get; init; }

    /// <summary>
    /// The thumbprint of the certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Thumbprint")]
    public string? Thumbprint { get; init; }

    /// <summary>
    /// The starting date-time from which the certificate is valid. Example: 2019-07-31T17:57:09Z
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidFrom")]
    public DateTimeOffset? ValidFrom { get; init; }

    /// <summary>
    /// The date-time after which the certificate is no longer valid. Example: 2024-07-31T17:57:09Z
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidTill")]
    public DateTimeOffset? ValidTill { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the certificate. Example: arn:aws:rds:us-east-1::cert:rds-ca-2019
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateArn")]
    public string? CertificateArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
