using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Field state after the change
/// </summary>
public record CellValueDtoHistoryEntryDtoVariantSkothl
{
    /// <summary>
    /// The stored value of the field at the time of the change
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public JsonElement? Value { get; init; }

    /// <summary>
    /// Snapshot of the field metadata at the time of the change
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldSnapshot")]
    public FieldSnapshotDtoCellValueDto? FieldSnapshot { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CellValueDtoHistoryEntryDtoVariantSkothl? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Value.ValueEquals(other.Value)
            && FieldSnapshot.ValueEquals(other.FieldSnapshot)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Value);
        hash.AddValue(FieldSnapshot);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
