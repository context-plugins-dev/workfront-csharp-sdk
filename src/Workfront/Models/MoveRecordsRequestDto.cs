using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Move request specifying which records to move and where
/// </summary>
public record MoveRecordsRequestDto
{
    /// <summary>
    /// IDs of the records to move, in the order they should appear at the destination.
    /// </summary>
    [JsonPropertyName("recordIds")]
    [MinLength(0)]
    [MaxLength(100)]
    public required IReadOnlyList<string> RecordIds { get; init; }

    /// <summary>
    /// Place the moved records immediately AFTER this record. Mutually exclusive with putBeforeRecordId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("putAfterRecordId")]
    public string? PutAfterRecordId { get; init; }

    /// <summary>
    /// Place the moved records immediately BEFORE this record. Mutually exclusive with putAfterRecordId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("putBeforeRecordId")]
    public string? PutBeforeRecordId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
