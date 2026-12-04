using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

public record RecordGroupDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldId")]
    public string? FieldId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public IReadOnlyDictionary<string, JsonElement>? Value
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordIds")]
    public IReadOnlyList<string>? RecordIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecordGroupDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FieldId.ValueEquals(other.FieldId)
            && Value.ValueEquals(other.Value)
            && RecordIds.ValueEquals(other.RecordIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FieldId);
        hash.AddValue(Value);
        hash.AddValue(RecordIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
