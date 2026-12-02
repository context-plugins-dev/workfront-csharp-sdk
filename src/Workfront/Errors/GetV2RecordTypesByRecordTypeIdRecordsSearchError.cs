using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Workfront.Core.ErrorResponse;
using Workfront.Core.Models;
using Workfront.Models;

namespace Workfront.Errors;

public sealed class GetV2RecordTypesByRecordTypeIdRecordsSearchError : ApiError
{
    private readonly Optional<V2ProblemDetail> _v2ProblemDetailValue;

    private GetV2RecordTypesByRecordTypeIdRecordsSearchError(Optional<V2ProblemDetail> v2ProblemDetailValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _v2ProblemDetailValue = v2ProblemDetailValue;
    }

    private static GetV2RecordTypesByRecordTypeIdRecordsSearchError AsV2ProblemDetail(V2ProblemDetail value) =>
        new(Optional<V2ProblemDetail>.Some(value), default);

    private static GetV2RecordTypesByRecordTypeIdRecordsSearchError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value) =>
        _v2ProblemDetailValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<V2ProblemDetail, TResult> onV2ProblemDetail,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetV2ProblemDetail(out var v2ProblemDetailValue) => onV2ProblemDetail(v2ProblemDetailValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GetV2RecordTypesByRecordTypeIdRecordsSearchError)} holds no value.")
        };

    public void Match(Action<V2ProblemDetail> onV2ProblemDetail, Action<RawError> otherwise)
    {
        if (TryGetV2ProblemDetail(out var v2ProblemDetailValue)) onV2ProblemDetail(v2ProblemDetailValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(GetV2RecordTypesByRecordTypeIdRecordsSearchError)} holds no value.");
    }

    private static Task<GetV2RecordTypesByRecordTypeIdRecordsSearchError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 403 or 404 or 500 => response.Json<V2ProblemDetail>().As(AsV2ProblemDetail),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetV2RecordTypesByRecordTypeIdRecordsSearchError> Response { get; } = new(Create);
}
