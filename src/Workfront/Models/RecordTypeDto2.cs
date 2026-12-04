using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Complete record type data including linkability settings and external options
/// </summary>
public record RecordTypeDto2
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

    /// <summary>
    /// External options for external record types
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalOptions")]
    public RecordTypeExternalOptionsDto2? ExternalOptions { get; init; }

    /// <summary>
    /// Indicates if this record type can be linked with all workspaces
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkableWithAllWorkspaces")]
    public bool? LinkableWithAllWorkspaces { get; init; }

    /// <summary>
    /// List of workspace IDs that this record type can be linked with
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkableWithWorkspaceIds")]
    public IReadOnlyList<string>? LinkableWithWorkspaceIds { get; init; }

    /// <summary>
    /// ID of the global record type workspace field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("globalRecordTypeWorkspaceFieldId")]
    public string? GlobalRecordTypeWorkspaceFieldId { get; init; }

    /// <summary>
    /// Indicates if this is a global record type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isGlobal")]
    public bool? IsGlobal { get; init; }

    /// <summary>
    /// List of subjects authorized to create dynamic record types from this global record type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizedToCreateDynamicRecordType")]
    public IReadOnlyList<AuthzSubjectDtoV2>? AuthorizedToCreateDynamicRecordType { get; init; }

    /// <summary>
    /// ID of the workspace where this global record type was originally created
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primaryWorkspaceId")]
    public string? PrimaryWorkspaceId { get; init; }

    /// <summary>
    /// List of workspace IDs that use this global record type dynamically
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dynamicWorkspaceIds")]
    public IReadOnlyList<string>? DynamicWorkspaceIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecordTypeDto2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Alias.ValueEquals(other.Alias)
            && DisplayName.ValueEquals(other.DisplayName)
            && Description.ValueEquals(other.Description)
            && PrimaryFieldId.ValueEquals(other.PrimaryFieldId)
            && Icon.ValueEquals(other.Icon)
            && Color.ValueEquals(other.Color)
            && IsExternal.ValueEquals(other.IsExternal)
            && SourceRecordTypeId.ValueEquals(other.SourceRecordTypeId)
            && PermissionSettings.ValueEquals(other.PermissionSettings)
            && ExternalOptions.ValueEquals(other.ExternalOptions)
            && LinkableWithAllWorkspaces.ValueEquals(other.LinkableWithAllWorkspaces)
            && LinkableWithWorkspaceIds.ValueEquals(other.LinkableWithWorkspaceIds)
            && GlobalRecordTypeWorkspaceFieldId.ValueEquals(other.GlobalRecordTypeWorkspaceFieldId)
            && IsGlobal.ValueEquals(other.IsGlobal)
            && AuthorizedToCreateDynamicRecordType.ValueEquals(other.AuthorizedToCreateDynamicRecordType)
            && PrimaryWorkspaceId.ValueEquals(other.PrimaryWorkspaceId)
            && DynamicWorkspaceIds.ValueEquals(other.DynamicWorkspaceIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedBy);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Alias);
        hash.AddValue(DisplayName);
        hash.AddValue(Description);
        hash.AddValue(PrimaryFieldId);
        hash.AddValue(Icon);
        hash.AddValue(Color);
        hash.AddValue(IsExternal);
        hash.AddValue(SourceRecordTypeId);
        hash.AddValue(PermissionSettings);
        hash.AddValue(ExternalOptions);
        hash.AddValue(LinkableWithAllWorkspaces);
        hash.AddValue(LinkableWithWorkspaceIds);
        hash.AddValue(GlobalRecordTypeWorkspaceFieldId);
        hash.AddValue(IsGlobal);
        hash.AddValue(AuthorizedToCreateDynamicRecordType);
        hash.AddValue(PrimaryWorkspaceId);
        hash.AddValue(DynamicWorkspaceIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
