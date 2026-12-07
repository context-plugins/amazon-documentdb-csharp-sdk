using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Enum;

namespace AmazonDocumentdb.Models.Enums;

/// <summary>
/// The status of synchronization of each Amazon DocumentDB cluster in the global cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SynchronizationStatus>))]
public sealed class SynchronizationStatus : OpenStringEnum<SynchronizationStatus>
{
    private SynchronizationStatus(string value) : base(value)
    {
    }

    public static readonly SynchronizationStatus Connected = new("connected");

    public static readonly SynchronizationStatus PendingResync = new("pending-resync");

    public TResult Match<TResult>(Func<TResult> onConnected,
        Func<TResult> onPendingResync,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Connected => onConnected(),
            _ when this == PendingResync => onPendingResync(),
            _ => otherwise(Value)
        };

    public void Match(Action onConnected, Action onPendingResync, Action<string> otherwise)
    {
        if (this == Connected) onConnected();
        else if (this == PendingResync) onPendingResync();
        else otherwise(Value);
    }
}
