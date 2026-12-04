using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Search criteria including filters, sorting, and grouping
/// </summary>
public record RecordSearchRequestDto
{
    /// <summary>
    /// ID of the record type to search within
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordTypeId")]
    public string? RecordTypeId { get; init; }

    /// <summary>
    /// Alias of the record type to search within
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordTypeAlias")]
    public string? RecordTypeAlias { get; init; }

    /// <summary>
    /// Filter criteria using the composite filter pattern. Supports recursive AND/OR nesting with strongly-typed conditions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filter")]
    public FilterGroupDtoRecordSearchRequestDto? Filter { get; init; }

    /// <summary>
    /// Sorting configuration for records
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sort")]
    public IReadOnlyList<SortDto>? Sort { get; init; }

    /// <summary>
    /// Grouping configuration for records
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public IReadOnlyList<GroupDto>? Group { get; init; }

    /// <summary>
    /// List of workspace IDs to scope the search to (for global record types)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopeWorkspaceIds")]
    public IReadOnlyList<string>? ScopeWorkspaceIds { get; init; }

    /// <summary>
    /// ID of the global record type workspace field (for global record types)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("globalRecordTypeWorkspaceFieldId")]
    public string? GlobalRecordTypeWorkspaceFieldId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecordSearchRequestDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecordTypeId.ValueEquals(other.RecordTypeId)
            && RecordTypeAlias.ValueEquals(other.RecordTypeAlias)
            && Filter.ValueEquals(other.Filter)
            && Sort.ValueEquals(other.Sort)
            && Group.ValueEquals(other.Group)
            && ScopeWorkspaceIds.ValueEquals(other.ScopeWorkspaceIds)
            && GlobalRecordTypeWorkspaceFieldId.ValueEquals(other.GlobalRecordTypeWorkspaceFieldId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecordTypeId);
        hash.AddValue(RecordTypeAlias);
        hash.AddValue(Filter);
        hash.AddValue(Sort);
        hash.AddValue(Group);
        hash.AddValue(ScopeWorkspaceIds);
        hash.AddValue(GlobalRecordTypeWorkspaceFieldId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
