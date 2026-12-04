using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// Date options for date-type formulas
/// </summary>
public record FieldDateOptionsFieldFormulaOptionsDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateFormat")]
    public DateFormatFieldDateOptions? DateFormat { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeFormat")]
    public TimeFormatFieldDateOptions? TimeFormat { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useSameTimezoneForAllCollaborators")]
    public bool? UseSameTimezoneForAllCollaborators { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezoneId")]
    public string? TimezoneId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
