using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// RFC 7807 Problem Details error response for V2 endpoints.
/// </summary>
public record V2ProblemDetailError
{
    /// <summary>
    /// Short, human-readable summary of the error type. Same for all occurrences of the same error.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    public required int Status { get; init; }

    /// <summary>
    /// Human-readable, resource-specific explanation of this error occurrence. Always English.
    /// </summary>
    [JsonPropertyName("detail")]
    public required string Detail
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Machine-readable error code (enum name).
    /// </summary>
    [JsonPropertyName("errorCode")]
    public required string ErrorCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Named parameters used to compose the detail message. Values are always strings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("messageArguments")]
    public IReadOnlyDictionary<string, string>? MessageArguments
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Request correlation ID for tracing and support.
    /// </summary>
    [JsonPropertyName("requestId")]
    public required string RequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Field-level or per-item error details. Present for validation, business-rule, or batch failures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errors")]
    public IReadOnlyList<V2FieldError>? Errors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2ProblemDetailError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Status.ValueEquals(other.Status)
            && Detail.ValueEquals(other.Detail)
            && ErrorCode.ValueEquals(other.ErrorCode)
            && MessageArguments.ValueEquals(other.MessageArguments)
            && RequestId.ValueEquals(other.RequestId)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Status);
        hash.AddValue(Detail);
        hash.AddValue(ErrorCode);
        hash.AddValue(MessageArguments);
        hash.AddValue(RequestId);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
