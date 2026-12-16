using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record ActionCreateDbInstanceRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "CreateDBInstance";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2014-10-31";

    /// <summary>
    /// The instance identifier. This parameter is stored as a lowercase string. Constraints: Must contain from 1 to 63 letters, numbers, or hyphens. The first character must be a letter. Cannot end with a hyphen or contain two consecutive hyphens. Example: mydbinstance
    /// </summary>
    [JsonPropertyName("DBInstanceIdentifier")]
    public required string DbInstanceIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The compute and memory capacity of the instance; for example, db.r5.large.
    /// </summary>
    [JsonPropertyName("DBInstanceClass")]
    public required string DbInstanceClass
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the database engine to be used for this instance. Valid value: docdb
    /// </summary>
    [JsonPropertyName("Engine")]
    public required string Engine
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon EC2 Availability Zone that the instance is created in. Default: A random, system-chosen Availability Zone in the endpoint's Amazon Web Services Region. Example: us-east-1d
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The time range each week during which system maintenance can occur, in Universal Coordinated Time (UTC). Format: ddd:hh24:mi-ddd:hh24:mi The default is a 30-minute window selected at random from an 8-hour block of time for each Amazon Web Services Region, occurring on a random day of the week. Valid days: Mon, Tue, Wed, Thu, Fri, Sat, Sun Constraints: Minimum 30-minute window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    /// <summary>
    /// This parameter does not apply to Amazon DocumentDB. Amazon DocumentDB does not perform minor version upgrades regardless of the value set. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoMinorVersionUpgrade")]
    public bool? AutoMinorVersionUpgrade { get; init; }

    /// <summary>
    /// The tags to be assigned to the instance. You can assign up to 10 tags to an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The identifier of the cluster that the instance will belong to.
    /// </summary>
    [JsonPropertyName("DBClusterIdentifier")]
    public required string DbClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A value that indicates whether to copy tags from the DB instance to snapshots of the DB instance. By default, tags are not copied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CopyTagsToSnapshot")]
    public bool? CopyTagsToSnapshot { get; init; }

    /// <summary>
    /// A value that specifies the order in which an Amazon DocumentDB replica is promoted to the primary instance after a failure of the existing primary instance. Default: 1 Valid values: 0-15
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PromotionTier")]
    public int? PromotionTier { get; init; }

    /// <summary>
    /// A value that indicates whether to enable Performance Insights for the DB Instance. For more information, see Using Amazon Performance Insights.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnablePerformanceInsights")]
    public bool? EnablePerformanceInsights { get; init; }

    /// <summary>
    /// The KMS key identifier for encryption of Performance Insights data. The KMS key identifier is the key ARN, key ID, alias ARN, or alias name for the KMS key. If you do not specify a value for PerformanceInsightsKMSKeyId, then Amazon DocumentDB uses your default KMS key. There is a default KMS key for your Amazon Web Services account. Your Amazon Web Services account has a different default KMS key for each Amazon Web Services region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformanceInsightsKMSKeyId")]
    public string? PerformanceInsightsKmsKeyId { get; init; }

    /// <summary>
    /// The CA certificate identifier to use for the DB instance's server certificate. For more information, see Updating Your Amazon DocumentDB TLS Certificates and Encrypting Data in Transit in the Amazon DocumentDB Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CACertificateIdentifier")]
    public string? CaCertificateIdentifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateDbInstanceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DbInstanceIdentifier.ValueEquals(other.DbInstanceIdentifier)
            && DbInstanceClass.ValueEquals(other.DbInstanceClass)
            && Engine.ValueEquals(other.Engine)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && AutoMinorVersionUpgrade.ValueEquals(other.AutoMinorVersionUpgrade)
            && Tags.ValueEquals(other.Tags)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && CopyTagsToSnapshot.ValueEquals(other.CopyTagsToSnapshot)
            && PromotionTier.ValueEquals(other.PromotionTier)
            && EnablePerformanceInsights.ValueEquals(other.EnablePerformanceInsights)
            && PerformanceInsightsKmsKeyId.ValueEquals(other.PerformanceInsightsKmsKeyId)
            && CaCertificateIdentifier.ValueEquals(other.CaCertificateIdentifier)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DbInstanceIdentifier);
        hash.AddValue(DbInstanceClass);
        hash.AddValue(Engine);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(AutoMinorVersionUpgrade);
        hash.AddValue(Tags);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(CopyTagsToSnapshot);
        hash.AddValue(PromotionTier);
        hash.AddValue(EnablePerformanceInsights);
        hash.AddValue(PerformanceInsightsKmsKeyId);
        hash.AddValue(CaCertificateIdentifier);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
