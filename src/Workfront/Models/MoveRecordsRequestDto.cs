using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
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
    public required IReadOnlyList<string> RecordIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    public virtual bool Equals(MoveRecordsRequestDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecordIds.ValueEquals(other.RecordIds)
            && PutAfterRecordId.ValueEquals(other.PutAfterRecordId)
            && PutBeforeRecordId.ValueEquals(other.PutBeforeRecordId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecordIds);
        hash.AddValue(PutAfterRecordId);
        hash.AddValue(PutBeforeRecordId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
