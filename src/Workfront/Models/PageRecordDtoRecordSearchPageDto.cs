using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Paginated records matching the search criteria
/// </summary>
public record PageRecordDtoRecordSearchPageDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalElements")]
    public long? TotalElements { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalPages")]
    public int? TotalPages { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pageable")]
    public PageableObject? Pageable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("first")]
    public bool? First { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last")]
    public bool? Last { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("size")]
    public int? Size { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public IReadOnlyList<RecordDto2>? Content { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("number")]
    public int? Number { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sort")]
    public SortObject? Sort { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfElements")]
    public int? NumberOfElements { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("empty")]
    public bool? Empty { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PageRecordDtoRecordSearchPageDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TotalElements.ValueEquals(other.TotalElements)
            && TotalPages.ValueEquals(other.TotalPages)
            && Pageable.ValueEquals(other.Pageable)
            && First.ValueEquals(other.First)
            && Last.ValueEquals(other.Last)
            && Size.ValueEquals(other.Size)
            && Content.ValueEquals(other.Content)
            && Number.ValueEquals(other.Number)
            && Sort.ValueEquals(other.Sort)
            && NumberOfElements.ValueEquals(other.NumberOfElements)
            && Empty.ValueEquals(other.Empty)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TotalElements);
        hash.AddValue(TotalPages);
        hash.AddValue(Pageable);
        hash.AddValue(First);
        hash.AddValue(Last);
        hash.AddValue(Size);
        hash.AddValue(Content);
        hash.AddValue(Number);
        hash.AddValue(Sort);
        hash.AddValue(NumberOfElements);
        hash.AddValue(Empty);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
