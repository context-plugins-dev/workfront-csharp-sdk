using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// Response envelope for V2 bulk record operations.
/// </summary>
public record RecordBulkResponseDto
{
    /// <summary>
    /// Overall bulk operation status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusRecordBulkResponseDto? Status { get; init; }

    /// <summary>
    /// Number of input items submitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total")]
    public int? Total { get; init; }

    /// <summary>
    /// Number of successful item results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("succeeded")]
    public int? Succeeded { get; init; }

    /// <summary>
    /// Number of failed item results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failed")]
    public int? Failed { get; init; }

    /// <summary>
    /// Request correlation ID for tracing and support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestId")]
    public string? RequestId { get; init; }

    /// <summary>
    /// Request-level errors affecting multiple items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errors")]
    public IReadOnlyList<RecordBulkRequestErrorDto>? Errors { get; init; }

    /// <summary>
    /// Per-item results in the same order as the input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("results")]
    public IReadOnlyList<RecordBulkResultItemDtoObject>? Results { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecordBulkResponseDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && Total.ValueEquals(other.Total)
            && Succeeded.ValueEquals(other.Succeeded)
            && Failed.ValueEquals(other.Failed)
            && RequestId.ValueEquals(other.RequestId)
            && Errors.ValueEquals(other.Errors)
            && Results.ValueEquals(other.Results)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(Total);
        hash.AddValue(Succeeded);
        hash.AddValue(Failed);
        hash.AddValue(RequestId);
        hash.AddValue(Errors);
        hash.AddValue(Results);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
