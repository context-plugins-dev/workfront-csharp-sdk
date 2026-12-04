using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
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

    public virtual bool Equals(DynamicFieldMetadataDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScopeWorkspaceId.ValueEquals(other.ScopeWorkspaceId)
            && DynamicFieldIds.ValueEquals(other.DynamicFieldIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScopeWorkspaceId);
        hash.AddValue(DynamicFieldIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
