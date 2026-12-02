using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Field metadata
/// </summary>
public record FieldMetadataDto
{
    /// <summary>
    /// Origin type of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("originType")]
    public string? OriginType { get; init; }

    /// <summary>
    /// Extended rollup information
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extendedRollup")]
    public string? ExtendedRollup { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
