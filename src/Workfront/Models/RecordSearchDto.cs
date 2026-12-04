using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

public record RecordSearchDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordTypeId")]
    public string? RecordTypeId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordTypeAlias")]
    public string? RecordTypeAlias { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public IReadOnlyDictionary<string, JsonElement>? Filters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupingFieldIds")]
    public IReadOnlyList<string>? GroupingFieldIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sorting")]
    public IReadOnlyList<RecordSorting>? Sorting { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offset")]
    public int? Offset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limit")]
    public int? Limit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rowOrderViewId")]
    public string? RowOrderViewId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecordSearchDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecordTypeId.ValueEquals(other.RecordTypeId)
            && RecordTypeAlias.ValueEquals(other.RecordTypeAlias)
            && Filters.ValueEquals(other.Filters)
            && GroupingFieldIds.ValueEquals(other.GroupingFieldIds)
            && Sorting.ValueEquals(other.Sorting)
            && Offset.ValueEquals(other.Offset)
            && Limit.ValueEquals(other.Limit)
            && RowOrderViewId.ValueEquals(other.RowOrderViewId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecordTypeId);
        hash.AddValue(RecordTypeAlias);
        hash.AddValue(Filters);
        hash.AddValue(GroupingFieldIds);
        hash.AddValue(Sorting);
        hash.AddValue(Offset);
        hash.AddValue(Limit);
        hash.AddValue(RowOrderViewId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
