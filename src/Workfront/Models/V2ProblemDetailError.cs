using System.Collections.Generic;
using System.Text.Json.Serialization;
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
    public required string Title { get; init; }

    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    public required int Status { get; init; }

    /// <summary>
    /// Human-readable, resource-specific explanation of this error occurrence. Always English.
    /// </summary>
    [JsonPropertyName("detail")]
    public required string Detail { get; init; }

    /// <summary>
    /// Machine-readable error code (enum name).
    /// </summary>
    [JsonPropertyName("errorCode")]
    public required string ErrorCode { get; init; }

    /// <summary>
    /// Named parameters used to compose the detail message. Values are always strings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("messageArguments")]
    public IReadOnlyDictionary<string, string>? MessageArguments { get; init; }

    /// <summary>
    /// Request correlation ID for tracing and support.
    /// </summary>
    [JsonPropertyName("requestId")]
    public required string RequestId { get; init; }

    /// <summary>
    /// Field-level or per-item error details. Present for validation, business-rule, or batch failures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errors")]
    public IReadOnlyList<V2FieldError>? Errors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
