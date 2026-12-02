using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// Grouping specification
/// </summary>
public record GroupDtoWorkfrontPlanningApiVersion2ViewsApi
{
    /// <summary>
    /// ID or alias of the field to group by
    /// </summary>
    [JsonPropertyName("fieldId")]
    [MinLength(1)]
    public required string FieldId { get; init; }

    /// <summary>
    /// Sort direction for the grouped values (asc or desc). Defaults to asc if omitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("direction")]
    public DirectionWorkfrontPlanningApiVersion2ViewsApi? Direction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
