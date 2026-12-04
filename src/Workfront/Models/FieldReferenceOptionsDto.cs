using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Reference field options
/// </summary>
public record FieldReferenceOptionsDto
{
    /// <summary>
    /// Whether multiple records can be selected
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("multiple")]
    public bool? Multiple { get; init; }

    /// <summary>
    /// Whether to show thumbnail
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("showThumbnail")]
    public bool? ShowThumbnail { get; init; }

    /// <summary>
    /// Whether to show title
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("showTitle")]
    public bool? ShowTitle { get; init; }

    /// <summary>
    /// Whether to show color
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("showColor")]
    public bool? ShowColor { get; init; }

    /// <summary>
    /// Referenced record type ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordTypeId")]
    public string? RecordTypeId { get; init; }

    /// <summary>
    /// Whether the reference is external
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isExternal")]
    public bool? IsExternal { get; init; }

    /// <summary>
    /// Whether to create a back reference
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createBackReference")]
    public bool? CreateBackReference { get; init; }

    /// <summary>
    /// Back reference field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("backField")]
    public FieldDtoFieldReferenceOptionsDto? BackField { get; init; }

    /// <summary>
    /// External options for external references
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalOptions")]
    public FieldReferenceExternalOptionsDtoFieldReferenceOptionsDto? ExternalOptions { get; init; }

    /// <summary>
    /// Filters for the reference field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public IReadOnlyDictionary<string, JsonElement>? Filters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Lookup fields for the reference
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookupFields")]
    public IReadOnlyList<FieldReferenceLookupFieldDto>? LookupFields { get; init; }

    /// <summary>
    /// Scope workspace IDs for global record types
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopeWorkspaceIds")]
    public IReadOnlyList<string>? ScopeWorkspaceIds { get; init; }

    /// <summary>
    /// Global record type workspace field ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("globalRecordTypeWorkspaceFieldId")]
    public string? GlobalRecordTypeWorkspaceFieldId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldReferenceOptionsDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Multiple.ValueEquals(other.Multiple)
            && ShowThumbnail.ValueEquals(other.ShowThumbnail)
            && ShowTitle.ValueEquals(other.ShowTitle)
            && ShowColor.ValueEquals(other.ShowColor)
            && RecordTypeId.ValueEquals(other.RecordTypeId)
            && IsExternal.ValueEquals(other.IsExternal)
            && CreateBackReference.ValueEquals(other.CreateBackReference)
            && BackField.ValueEquals(other.BackField)
            && ExternalOptions.ValueEquals(other.ExternalOptions)
            && Filters.ValueEquals(other.Filters)
            && LookupFields.ValueEquals(other.LookupFields)
            && ScopeWorkspaceIds.ValueEquals(other.ScopeWorkspaceIds)
            && GlobalRecordTypeWorkspaceFieldId.ValueEquals(other.GlobalRecordTypeWorkspaceFieldId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Multiple);
        hash.AddValue(ShowThumbnail);
        hash.AddValue(ShowTitle);
        hash.AddValue(ShowColor);
        hash.AddValue(RecordTypeId);
        hash.AddValue(IsExternal);
        hash.AddValue(CreateBackReference);
        hash.AddValue(BackField);
        hash.AddValue(ExternalOptions);
        hash.AddValue(Filters);
        hash.AddValue(LookupFields);
        hash.AddValue(ScopeWorkspaceIds);
        hash.AddValue(GlobalRecordTypeWorkspaceFieldId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
