using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

public record RecordTypeSectionDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordTypeIds")]
    public IReadOnlyList<string>? RecordTypeIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecordTypeSectionDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && DisplayName.ValueEquals(other.DisplayName)
            && RecordTypeIds.ValueEquals(other.RecordTypeIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(DisplayName);
        hash.AddValue(RecordTypeIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
