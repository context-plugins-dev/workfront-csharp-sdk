using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// User-specific configuration options
/// </summary>
public record FieldUserOptionsDtoFieldSnapshotDto
{
    /// <summary>
    /// Whether multiple users can be selected
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("multipleUsersAllowed")]
    public bool? MultipleUsersAllowed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
