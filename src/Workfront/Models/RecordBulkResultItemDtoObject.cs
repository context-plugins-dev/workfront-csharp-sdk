using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// Result for one input item in a bulk record operation.
/// </summary>
public record RecordBulkResultItemDtoObject
{
    /// <summary>
    /// Zero-based index of the input item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestIndex")]
    public int? RequestIndex { get; init; }

    /// <summary>
    /// Record ID for this item when available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Per-item operation status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public Status? Status { get; init; }

    /// <summary>
    /// Error payload. Present only when status is error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public RecordBulkItemErrorDtoRecordBulkResultItemDtoObject? Error { get; init; }

    /// <summary>
    /// Record payload. Present on successful create, update, and patch items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("record")]
    public RecordDto2RecordBulkResultItemDtoObject? Record { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
