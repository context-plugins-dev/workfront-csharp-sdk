using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Base record type data containing common record type properties
/// </summary>
public record RecordTypeBaseDto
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
    public UserReferenceDtoVariantJdvawb? CreatedBy { get; init; }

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
    public UserReferenceDtoVariantTbjfnl? UpdatedBy { get; init; }

    /// <summary>
    /// Date/time when this entity was last updated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    [RegularExpression("yyyy-MM-dd'T'HH:mm:ss.SSS'Z'")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// Unique alias identifier for the record type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alias")]
    public string? Alias { get; init; }

    /// <summary>
    /// Display name of the record type. Maximum 255 characters; cannot be blank.
    /// </summary>
    [JsonPropertyName("displayName")]
    [StringLength(255, MinimumLength = 0)]
    public required string DisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Description of the record type purpose. Maximum 1024 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [StringLength(1024, MinimumLength = 0)]
    public string? Description { get; init; }

    /// <summary>
    /// ID of the primary field for this record type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primaryFieldId")]
    public string? PrimaryFieldId { get; init; }

    /// <summary>
    /// Icon identifier for the record type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public string? Icon { get; init; }

    /// <summary>
    /// Color theme for the record type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("color")]
    public string? Color { get; init; }

    /// <summary>
    /// Indicates if this is an external record type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isExternal")]
    public bool? IsExternal { get; init; }

    /// <summary>
    /// ID of an existing global record type to attach to the workspace (used only on create). When provided, the record type is not created but attached as a dynamic usage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceRecordTypeId")]
    public string? SourceRecordTypeId { get; init; }

    /// <summary>
    /// Default record-level permission rule for this record type. On read, the resolved rule for the current workspace context (defaulted to OPEN when never configured); omitted when the default-record-permissions feature is disabled. On PATCH/PUT, set this to configure the rule — for global record types it applies to the workspace given by the scopeWorkspaceId query param (defaulting to the primary workspace).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("permissionSettings")]
    public RecordTypePermissionSettingsDtoVariantZnhpzr? PermissionSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
