using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// Formula field options
/// </summary>
public record FieldFormulaOptionsDto
{
    /// <summary>
    /// Formula expression
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formula")]
    public string? Formula { get; init; }

    /// <summary>
    /// Return type of the formula
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("returnType")]
    public ReturnType? ReturnType { get; init; }

    /// <summary>
    /// Number options for number-type formulas
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOptions")]
    public FieldNumberOptionsFieldFormulaOptionsDto? NumberOptions { get; init; }

    /// <summary>
    /// Date options for date-type formulas
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateOptions")]
    public FieldDateOptionsFieldFormulaOptionsDto? DateOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
