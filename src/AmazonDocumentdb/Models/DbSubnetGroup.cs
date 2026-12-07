using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Extensions;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Models;

public record DbSubnetGroup
{
    /// <summary>
    /// The name of the subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSubnetGroupName")]
    public string? DbSubnetGroupName { get; init; }

    /// <summary>
    /// Provides the description of the subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSubnetGroupDescription")]
    public string? DbSubnetGroupDescription { get; init; }

    /// <summary>
    /// Provides the virtual private cloud (VPC) ID of the subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// Provides the status of the subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetGroupStatus")]
    public string? SubnetGroupStatus { get; init; }

    /// <summary>
    /// Detailed information about one or more subnets within a subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subnets")]
    public IReadOnlyList<Subnet>? Subnets { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the DB subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DBSubnetGroupArn")]
    public string? DbSubnetGroupArn { get; init; }

    /// <summary>
    /// The network type of the DB subnet group. Valid Values: IPV4 | DUAL A DBSubnetGroup can support only the IPv4 protocol or the IPv4 and the IPv6 protocols (DUAL).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedNetworkTypes")]
    public IReadOnlyList<string>? SupportedNetworkTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DbSubnetGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbSubnetGroupName.ValueEquals(other.DbSubnetGroupName)
            && DbSubnetGroupDescription.ValueEquals(other.DbSubnetGroupDescription)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetGroupStatus.ValueEquals(other.SubnetGroupStatus)
            && Subnets.ValueEquals(other.Subnets)
            && DbSubnetGroupArn.ValueEquals(other.DbSubnetGroupArn)
            && SupportedNetworkTypes.ValueEquals(other.SupportedNetworkTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbSubnetGroupName);
        hash.AddValue(DbSubnetGroupDescription);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetGroupStatus);
        hash.AddValue(Subnets);
        hash.AddValue(DbSubnetGroupArn);
        hash.AddValue(SupportedNetworkTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
