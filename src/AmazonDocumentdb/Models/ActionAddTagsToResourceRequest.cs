using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ActionAddTagsToResourceRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "AddTagsToResource";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2014-10-31";

    /// <summary>
    /// The Amazon DocumentDB resource that the tags are added to. This value is an Amazon Resource Name .
    /// </summary>
    [JsonPropertyName("ResourceName")]
    public required string ResourceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags to be assigned to the Amazon DocumentDB resource.
    /// </summary>
    [JsonPropertyName("Tags")]
    public required IReadOnlyList<Tag> Tags
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionAddTagsToResourceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ResourceName.ValueEquals(other.ResourceName)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(ResourceName);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
