using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// Number field options for number, percentage, and currency fields
/// </summary>
public record FieldNumberOptionsDto
{
    /// <summary>
    /// Decimal places (0-4)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("precision")]
    public int? Precision { get; init; }

    /// <summary>
    /// Whether negative values are allowed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowNegatives")]
    public bool? AllowNegatives { get; init; }

    /// <summary>
    /// Currency code (e.g. USD, EUR, GBP); only for currency fields
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public Currency? Currency { get; init; }

    /// <summary>
    /// Display format: TEXT (default), PROGRESS_BAR, or PROGRESS_CIRCLE
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("visualizationType")]
    public VisualizationType? VisualizationType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
