using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Workspace-member inheritance setting for a record type
/// </summary>
public record InheritanceDto
{
    /// <summary>
    /// When true, workspace members inherit their workspace-level access on this record type. When false, workspace members are restricted to view-only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inherited")]
    public bool? Inherited { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
