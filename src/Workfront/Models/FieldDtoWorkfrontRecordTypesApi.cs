using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

public record FieldDtoWorkfrontRecordTypesApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedBy")]
    public string? UpdatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerId")]
    public string? CustomerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imsOrgId")]
    public string? ImsOrgId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alias")]
    public string? Alias { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkedField")]
    public FieldDtoWorkfrontRecordTypesApi? LinkedField { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public IReadOnlyList<FieldOptionDtoWorkfrontRecordTypesApi>? Options { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateOptions")]
    public FieldDateOptionsDtoWorkfrontRecordTypesApi? DateOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOptions")]
    public FieldNumberOptionsDtoWorkfrontRecordTypesApi? NumberOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("referenceOptions")]
    public FieldReferenceOptionsDtoWorkfrontRecordTypesApi? ReferenceOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookupOptions")]
    public FieldLookupOptionsDtoWorkfrontRecordTypesApi? LookupOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formulaOptions")]
    public FieldFormulaOptionsDtoWorkfrontRecordTypesApi? FormulaOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userOptions")]
    public FieldUserOptionsDtoWorkfrontRecordTypesApi? UserOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasError")]
    public bool? HasError { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldDtoWorkfrontRecordTypesApi? other)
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
            && CustomerId.ValueEquals(other.CustomerId)
            && ImsOrgId.ValueEquals(other.ImsOrgId)
            && Alias.ValueEquals(other.Alias)
            && DisplayName.ValueEquals(other.DisplayName)
            && Type.ValueEquals(other.Type)
            && LinkedField.ValueEquals(other.LinkedField)
            && Description.ValueEquals(other.Description)
            && Options.ValueEquals(other.Options)
            && DateOptions.ValueEquals(other.DateOptions)
            && NumberOptions.ValueEquals(other.NumberOptions)
            && ReferenceOptions.ValueEquals(other.ReferenceOptions)
            && LookupOptions.ValueEquals(other.LookupOptions)
            && FormulaOptions.ValueEquals(other.FormulaOptions)
            && UserOptions.ValueEquals(other.UserOptions)
            && HasError.ValueEquals(other.HasError)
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
        hash.AddValue(CustomerId);
        hash.AddValue(ImsOrgId);
        hash.AddValue(Alias);
        hash.AddValue(DisplayName);
        hash.AddValue(Type);
        hash.AddValue(LinkedField);
        hash.AddValue(Description);
        hash.AddValue(Options);
        hash.AddValue(DateOptions);
        hash.AddValue(NumberOptions);
        hash.AddValue(ReferenceOptions);
        hash.AddValue(LookupOptions);
        hash.AddValue(FormulaOptions);
        hash.AddValue(UserOptions);
        hash.AddValue(HasError);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
