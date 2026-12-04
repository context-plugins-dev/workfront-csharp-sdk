using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// Linked field for reference and lookup fields
/// </summary>
public record FieldDtoFieldDtoFieldReferenceOptionsDto
{
    /// <summary>
    /// Unique identifier of the field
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
    public UserReferenceDtoFieldDto? UpdatedBy { get; init; }

    /// <summary>
    /// Date/time when this entity was last updated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    [RegularExpression("yyyy-MM-dd'T'HH:mm:ss.SSS'Z'")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// Unique alias identifier for the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alias")]
    public string? Alias { get; init; }

    /// <summary>
    /// Display name of the field. Maximum 256 characters; must be unique within the parent record type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    [StringLength(256, MinimumLength = 0)]
    public string? DisplayName { get; init; }

    /// <summary>
    /// Type of the field. Subject to per-record-type quotas: max 20 PARAGRAPH (long text), max 20 FORMULA, max 30 REFERENCE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeEnum? Type { get; init; }

    /// <summary>
    /// Description of the field. Maximum 512 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [StringLength(512, MinimumLength = 0)]
    public string? Description { get; init; }

    /// <summary>
    /// Linked field for reference and lookup fields
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkedField")]
    public FieldDtoFieldDtoFieldReferenceOptionsDto? LinkedField { get; init; }

    /// <summary>
    /// Field options for single-select and multi-select fields
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public IReadOnlyList<FieldOptionDto>? Options { get; init; }

    /// <summary>
    /// Default options for single-select and multi-select fields
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultOptions")]
    public IReadOnlyList<string>? DefaultOptions { get; init; }

    /// <summary>
    /// Date field options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateOptions")]
    public FieldDateOptionsDto? DateOptions { get; init; }

    /// <summary>
    /// Number field options for number, percentage, and currency fields
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOptions")]
    public FieldNumberOptionsDto? NumberOptions { get; init; }

    /// <summary>
    /// Reference field options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("referenceOptions")]
    public FieldReferenceOptionsDto? ReferenceOptions { get; init; }

    /// <summary>
    /// Lookup field options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookupOptions")]
    public FieldLookupOptionsDto? LookupOptions { get; init; }

    /// <summary>
    /// Formula field options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formulaOptions")]
    public FieldFormulaOptionsDto? FormulaOptions { get; init; }

    /// <summary>
    /// User field options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userOptions")]
    public FieldUserOptionsDto? UserOptions { get; init; }

    /// <summary>
    /// Default user option
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultUsers")]
    public IReadOnlyList<string>? DefaultUsers { get; init; }

    /// <summary>
    /// Attachment field options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachmentOptions")]
    public FieldAttachmentOptionsDto? AttachmentOptions { get; init; }

    /// <summary>
    /// Indicates if the field has an error
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasError")]
    public bool? HasError { get; init; }

    /// <summary>
    /// Indicates if the long text field is HTML native
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isHtmlNative")]
    public bool? IsHtmlNative { get; init; }

    /// <summary>
    /// Field metadata
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public FieldMetadataDto? Metadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldDtoFieldDtoFieldReferenceOptionsDto? other)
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
            && Type.ValueEquals(other.Type)
            && Description.ValueEquals(other.Description)
            && LinkedField.ValueEquals(other.LinkedField)
            && Options.ValueEquals(other.Options)
            && DefaultOptions.ValueEquals(other.DefaultOptions)
            && DateOptions.ValueEquals(other.DateOptions)
            && NumberOptions.ValueEquals(other.NumberOptions)
            && ReferenceOptions.ValueEquals(other.ReferenceOptions)
            && LookupOptions.ValueEquals(other.LookupOptions)
            && FormulaOptions.ValueEquals(other.FormulaOptions)
            && UserOptions.ValueEquals(other.UserOptions)
            && DefaultUsers.ValueEquals(other.DefaultUsers)
            && AttachmentOptions.ValueEquals(other.AttachmentOptions)
            && HasError.ValueEquals(other.HasError)
            && IsHtmlNative.ValueEquals(other.IsHtmlNative)
            && Metadata.ValueEquals(other.Metadata)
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
        hash.AddValue(Type);
        hash.AddValue(Description);
        hash.AddValue(LinkedField);
        hash.AddValue(Options);
        hash.AddValue(DefaultOptions);
        hash.AddValue(DateOptions);
        hash.AddValue(NumberOptions);
        hash.AddValue(ReferenceOptions);
        hash.AddValue(LookupOptions);
        hash.AddValue(FormulaOptions);
        hash.AddValue(UserOptions);
        hash.AddValue(DefaultUsers);
        hash.AddValue(AttachmentOptions);
        hash.AddValue(HasError);
        hash.AddValue(IsHtmlNative);
        hash.AddValue(Metadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
