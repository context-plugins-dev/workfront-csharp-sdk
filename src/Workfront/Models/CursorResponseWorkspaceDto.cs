using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Cursor-paginated list of workspaces
/// </summary>
public record CursorResponseWorkspaceDto
{
    /// <summary>
    /// List of workspaces in the current page
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public IReadOnlyList<WorkspaceBaseDto>? Content { get; init; }

    /// <summary>
    /// Cursor metadata for fetching subsequent pages
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cursor")]
    public CursorInfo2? Cursor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
