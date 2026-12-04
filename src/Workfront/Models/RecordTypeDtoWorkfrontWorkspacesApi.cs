using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

public record RecordTypeDtoWorkfrontWorkspacesApi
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
    [JsonPropertyName("permission")]
    public Permission? Permission { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primaryFieldId")]
    public string? PrimaryFieldId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public string? Icon { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("color")]
    public string? Color { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fields")]
    public IReadOnlyList<FieldDtoWorkfrontWorkspacesApi>? Fields { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isExternal")]
    public bool? IsExternal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalOptions")]
    public RecordTypeExternalOptionsDto? ExternalOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecordTypeDtoWorkfrontWorkspacesApi? other)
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
            && Permission.ValueEquals(other.Permission)
            && PrimaryFieldId.ValueEquals(other.PrimaryFieldId)
            && Icon.ValueEquals(other.Icon)
            && Description.ValueEquals(other.Description)
            && Color.ValueEquals(other.Color)
            && Fields.ValueEquals(other.Fields)
            && IsExternal.ValueEquals(other.IsExternal)
            && ExternalOptions.ValueEquals(other.ExternalOptions)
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
        hash.AddValue(Permission);
        hash.AddValue(PrimaryFieldId);
        hash.AddValue(Icon);
        hash.AddValue(Description);
        hash.AddValue(Color);
        hash.AddValue(Fields);
        hash.AddValue(IsExternal);
        hash.AddValue(ExternalOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
