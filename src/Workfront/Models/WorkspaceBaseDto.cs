using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Base class for Workspace DTOs containing common workspace properties
/// </summary>
public record WorkspaceBaseDto
{
    /// <summary>
    /// Unique identifier of the entity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// User who created this entity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public UserReferenceDto3? CreatedBy { get; init; }

    /// <summary>
    /// Date/time when this entity was created
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    [RegularExpression("yyyy-MM-dd'T'HH:mm:ss.SSS'Z'")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// User who last updated this entity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedBy")]
    public UserReferenceDto1? UpdatedBy { get; init; }

    /// <summary>
    /// Date/time when this entity was last updated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    [RegularExpression("yyyy-MM-dd'T'HH:mm:ss.SSS'Z'")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// Unique alias identifier for the workspace
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alias")]
    public string? Alias { get; init; }

    /// <summary>
    /// Display name of the workspace. Maximum 256 characters; cannot be blank.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [StringLength(256, MinimumLength = 0)]
    [RegularExpression("(?s)^\\s*\\S.*$")]
    public string? Name { get; init; }

    /// <summary>
    /// Description of the workspace purpose and content. Maximum 1024 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [StringLength(1024, MinimumLength = 0)]
    public string? Description { get; init; }

    /// <summary>
    /// Color theme for the workspace
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("color")]
    public string? Color { get; init; }

    /// <summary>
    /// Icon identifier for the workspace
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public string? Icon { get; init; }

    /// <summary>
    /// User ID of the workspace owner
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ownerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// List of record type sections for organizing record types
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordTypeSections")]
    public IReadOnlyList<RecordTypeSectionDto2>? RecordTypeSections { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
