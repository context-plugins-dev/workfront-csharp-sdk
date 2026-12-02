using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// Sort specification
/// </summary>
public record SortDto
{
    /// <summary>
    /// ID or alias of the field to sort by
    /// </summary>
    [JsonPropertyName("fieldId")]
    [MinLength(1)]
    public required string FieldId { get; init; }

    /// <summary>
    /// Sort direction (asc or desc). Defaults to asc if omitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("direction")]
    public Direction1? Direction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
