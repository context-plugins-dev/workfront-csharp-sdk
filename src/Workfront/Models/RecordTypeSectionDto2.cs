using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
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
    public required string DisplayName { get; init; }

    /// <summary>
    /// List of record type IDs included in this section
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordTypeIds")]
    public IReadOnlyList<string>? RecordTypeIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
