using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

public record RecordColoring
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selected")]
    public Selected? Selected { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldId")]
    public string? FieldId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("highlightFullRow")]
    public bool? HighlightFullRow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterColoringRules")]
    public IReadOnlyList<FilterColoringRule>? FilterColoringRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecordColoring? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Selected.ValueEquals(other.Selected)
            && FieldId.ValueEquals(other.FieldId)
            && HighlightFullRow.ValueEquals(other.HighlightFullRow)
            && FilterColoringRules.ValueEquals(other.FilterColoringRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Selected);
        hash.AddValue(FieldId);
        hash.AddValue(HighlightFullRow);
        hash.AddValue(FilterColoringRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
