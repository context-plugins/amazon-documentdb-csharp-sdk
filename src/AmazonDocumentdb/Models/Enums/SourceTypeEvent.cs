using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Enum;

namespace AmazonDocumentdb.Models.Enums;

/// <summary>
/// Specifies the source type for this event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceTypeEvent>))]
public sealed class SourceTypeEvent : OpenStringEnum<SourceTypeEvent>
{
    private SourceTypeEvent(string value) : base(value)
    {
    }

    public static readonly SourceTypeEvent DbInstance = new("db-instance");

    public static readonly SourceTypeEvent DbParameterGroup = new("db-parameter-group");

    public static readonly SourceTypeEvent DbSecurityGroup = new("db-security-group");

    public static readonly SourceTypeEvent DbSnapshot = new("db-snapshot");

    public static readonly SourceTypeEvent DbCluster = new("db-cluster");

    public static readonly SourceTypeEvent DbClusterSnapshot = new("db-cluster-snapshot");

    public TResult Match<TResult>(Func<TResult> onDbInstance,
        Func<TResult> onDbParameterGroup,
        Func<TResult> onDbSecurityGroup,
        Func<TResult> onDbSnapshot,
        Func<TResult> onDbCluster,
        Func<TResult> onDbClusterSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DbInstance => onDbInstance(),
            _ when this == DbParameterGroup => onDbParameterGroup(),
            _ when this == DbSecurityGroup => onDbSecurityGroup(),
            _ when this == DbSnapshot => onDbSnapshot(),
            _ when this == DbCluster => onDbCluster(),
            _ when this == DbClusterSnapshot => onDbClusterSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onDbInstance,
        Action onDbParameterGroup,
        Action onDbSecurityGroup,
        Action onDbSnapshot,
        Action onDbCluster,
        Action onDbClusterSnapshot,
        Action<string> otherwise)
    {
        if (this == DbInstance) onDbInstance();
        else if (this == DbParameterGroup) onDbParameterGroup();
        else if (this == DbSecurityGroup) onDbSecurityGroup();
        else if (this == DbSnapshot) onDbSnapshot();
        else if (this == DbCluster) onDbCluster();
        else if (this == DbClusterSnapshot) onDbClusterSnapshot();
        else otherwise(Value);
    }
}
