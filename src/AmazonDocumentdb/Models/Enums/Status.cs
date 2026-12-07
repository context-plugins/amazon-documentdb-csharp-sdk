using System;
using System.Text.Json.Serialization;
using AmazonDocumentdb.Core.Enum;

namespace AmazonDocumentdb.Models.Enums;

/// <summary>
/// The current status of the global cluster. Possible values are as follows: pending – The service received a request to switch over or fail over the global cluster. The global cluster's primary cluster and the specified secondary cluster are being verified before the operation starts. failing-over – The chosen secondary cluster is being promoted to become the new primary cluster to fail over the global cluster. cancelling – The request to switch over or fail over the global cluster was cancelled and the primary cluster and the selected secondary cluster are returning to their previous states.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Pending = new("pending");

    public static readonly Status FailingOver = new("failing-over");

    public static readonly Status Cancelling = new("cancelling");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onFailingOver,
        Func<TResult> onCancelling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == FailingOver => onFailingOver(),
            _ when this == Cancelling => onCancelling(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onFailingOver, Action onCancelling, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == FailingOver) onFailingOver();
        else if (this == Cancelling) onCancelling();
        else otherwise(Value);
    }
}
