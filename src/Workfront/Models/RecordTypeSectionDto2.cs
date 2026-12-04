using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Section for organizing and grouping record types within a workspace. Sections are ordered by their position in the array.
/// </summary>
public record RecordTypeSectionDto2
{
    /// <summary>
    /// Display name of the record type section
    /// </summary>
    [JsonPropertyName("displayName")]
    [StringLength(256, MinimumLength = 0)]
    public required string DisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of record type IDs included in this section
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordTypeIds")]
    public IReadOnlyList<string>? RecordTypeIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecordTypeSectionDto2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DisplayName.ValueEquals(other.DisplayName)
            && RecordTypeIds.ValueEquals(other.RecordTypeIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DisplayName);
        hash.AddValue(RecordTypeIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
