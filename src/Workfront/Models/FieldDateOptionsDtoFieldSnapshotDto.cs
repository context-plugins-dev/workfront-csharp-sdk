using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// Date-specific configuration options
/// </summary>
public record FieldDateOptionsDtoFieldSnapshotDto
{
    /// <summary>
    /// Date format
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateFormat")]
    public DateFormat? DateFormat { get; init; }

    /// <summary>
    /// Time format
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeFormat")]
    public TimeFormat? TimeFormat { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
