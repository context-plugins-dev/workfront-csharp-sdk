using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Workfront.Core.ErrorResponse;
using Workfront.Core.Models;
using Workfront.Models;

namespace Workfront.Errors;

public sealed class GetV2WorkspacesError : ApiError
{
    private readonly Optional<V2ProblemDetail> _v2ProblemDetailValue;

    private GetV2WorkspacesError(Optional<V2ProblemDetail> v2ProblemDetailValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _v2ProblemDetailValue = v2ProblemDetailValue;
    }

    private static GetV2WorkspacesError AsV2ProblemDetail(V2ProblemDetail value) =>
        new(Optional<V2ProblemDetail>.Some(value), default);

    private static GetV2WorkspacesError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value) =>
        _v2ProblemDetailValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<V2ProblemDetail, TResult> onV2ProblemDetail,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetV2ProblemDetail(out var v2ProblemDetailValue) => onV2ProblemDetail(v2ProblemDetailValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetV2WorkspacesError)} holds no value.")
        };

    public void Match(Action<V2ProblemDetail> onV2ProblemDetail, Action<RawError> otherwise)
    {
        if (TryGetV2ProblemDetail(out var v2ProblemDetailValue)) onV2ProblemDetail(v2ProblemDetailValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetV2WorkspacesError)} holds no value.");
    }

    private static Task<GetV2WorkspacesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 403 or 500 => response.Json<V2ProblemDetail>().As(AsV2ProblemDetail),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetV2WorkspacesError> Response { get; } = new(Create);
}
