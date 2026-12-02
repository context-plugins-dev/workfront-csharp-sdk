using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Current user's effective permissions on a resource
/// </summary>
public record PermissionDto
{
    /// <summary>
    /// Whether the user can view this resource
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canView")]
    public bool? CanView { get; init; }

    /// <summary>
    /// Whether the user can edit this resource
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canEdit")]
    public bool? CanEdit { get; init; }

    /// <summary>
    /// Whether the user can delete this resource
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canDelete")]
    public bool? CanDelete { get; init; }

    /// <summary>
    /// Whether the user can add items to this resource
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canAdd")]
    public bool? CanAdd { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
