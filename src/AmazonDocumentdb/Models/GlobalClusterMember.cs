using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;
using AmazonDocumentdb.Models.Enums;

namespace AmazonDocumentdb.Models;

public record GlobalClusterMember
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for each Amazon DocumentDB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBClusterArn")]
    public string? DbClusterArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for each read-only secondary cluster associated with the Amazon DocumentDB global cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Readers")]
    public IReadOnlyList<string>? Readers { get; init; }

    /// <summary>
    /// Specifies whether the Amazon DocumentDB cluster is the primary cluster (that is, has read-write capability) for the Amazon DocumentDB global cluster with which it is associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsWriter")]
    public bool? IsWriter { get; init; }

    /// <summary>
    /// The status of synchronization of each Amazon DocumentDB cluster in the global cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SynchronizationStatus")]
    public SynchronizationStatus? SynchronizationStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlobalClusterMember? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbClusterArn.ValueEquals(other.DbClusterArn)
            && Readers.ValueEquals(other.Readers)
            && IsWriter.ValueEquals(other.IsWriter)
            && SynchronizationStatus.ValueEquals(other.SynchronizationStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbClusterArn);
        hash.AddValue(Readers);
        hash.AddValue(IsWriter);
        hash.AddValue(SynchronizationStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
