using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Core.Validation.Attributes;

namespace Workfront.Models;

/// <summary>
/// Dynamic field metadata for global/dynamic record types
/// </summary>
public record DynamicFieldMetadataDto
{
    /// <summary>
    /// Workspace ID this view is scoped to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopeWorkspaceId")]
    public string? ScopeWorkspaceId { get; init; }

    /// <summary>
    /// Field IDs that are workspace-specific (dynamic) in this view
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dynamicFieldIds")]
    [UniqueItems]
    public IReadOnlyList<string>? DynamicFieldIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
