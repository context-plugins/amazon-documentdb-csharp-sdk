using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ServerlessV2PlatformVersionInfo
{
    /// <summary>
    /// The version number of the serverless platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessV2PlatformVersion")]
    public string? ServerlessV2PlatformVersion { get; init; }

    /// <summary>
    /// The description of the serverless platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessV2PlatformVersionDescription")]
    public string? ServerlessV2PlatformVersionDescription { get; init; }

    /// <summary>
    /// The name of the database engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessV2FeaturesSupport")]
    public ServerlessV2FeaturesSupport? ServerlessV2FeaturesSupport { get; init; }

    /// <summary>
    /// The status of the serverless platform. Valid statuses are the following: enabled - The platform version is in use. disabled - The platform version is not in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// Specifies whether this platform version is the default version for the engine. The default platform version is the version used for new DB clusters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsDefault")]
    public bool? IsDefault { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
