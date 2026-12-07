using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonDocumentdb.Core.ErrorResponse;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Errors;

public sealed class DeleteDbCluster2Error : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteDbCluster2Error(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteDbCluster2Error AsNoContent(RawError value) => new(Optional<RawError>.Some(value), default);

    private static DeleteDbCluster2Error AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteDbCluster2Error)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteDbCluster2Error)} holds no value.");
    }

    private static Task<DeleteDbCluster2Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 404 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteDbCluster2Error> Response { get; } = new(Create);
}
