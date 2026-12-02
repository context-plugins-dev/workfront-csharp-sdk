using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Snapshot of field metadata captured at the time of the change
/// </summary>
public record FieldSnapshotDto
{
    /// <summary>
    /// ID of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Type of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// Display name of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// Description of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Whether the field has a configuration error
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasError")]
    public bool? HasError { get; init; }

    /// <summary>
    /// Options for single-select or multi-select fields
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public IReadOnlyList<FieldOptionDto>? Options { get; init; }

    /// <summary>
    /// Date-specific configuration options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateOptions")]
    public FieldDateOptionsDto1? DateOptions { get; init; }

    /// <summary>
    /// Number-specific configuration options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOptions")]
    public FieldNumberOptionsDto2? NumberOptions { get; init; }

    /// <summary>
    /// User-specific configuration options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userOptions")]
    public FieldUserOptionsDto2? UserOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
