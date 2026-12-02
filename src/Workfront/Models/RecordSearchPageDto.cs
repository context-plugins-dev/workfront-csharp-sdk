using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Paginated search response containing records and groups
/// </summary>
public record RecordSearchPageDto
{
    /// <summary>
    /// Paginated records matching the search criteria
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("records")]
    public PageRecordDto2? Records { get; init; }

    /// <summary>
    /// List of record groups (if grouping was requested)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groups")]
    public IReadOnlyList<RecordGroupDto2>? Groups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
