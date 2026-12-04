using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Lookup field options
/// </summary>
public record FieldLookupOptionsDto
{
    /// <summary>
    /// Reference field ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("referenceFieldId")]
    public string? ReferenceFieldId { get; init; }

    /// <summary>
    /// Rollup function (e.g., SUM, AVG, COUNT)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollup")]
    public string? Rollup { get; init; }

    /// <summary>
    /// Source field being looked up
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceField")]
    public FieldDtoFieldLookupOptionsDto? SourceField { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
