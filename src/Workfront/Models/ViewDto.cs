using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;
using Workfront.Models.AnyOf;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// View data containing all view properties
/// </summary>
public record ViewDto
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
    public UserReferenceDtoViewDto? CreatedBy { get; init; }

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
    public UserReferenceDtoViewDtoVariantTbjfnl? UpdatedBy { get; init; }

    /// <summary>
    /// Date/time when this entity was last updated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    [RegularExpression("yyyy-MM-dd'T'HH:mm:ss.SSS'Z'")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// Name of the view. Maximum 255 characters; cannot be blank. Each record type allows up to 100 personal views.
    /// </summary>
    [JsonPropertyName("name")]
    [StringLength(255, MinimumLength = 0)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of the view (TABLE, TIMELINE, CALENDAR, LIST, GALLERY)
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeWorkfrontPlanningApiVersion2ViewsApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of the record type this view belongs to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordTypeId")]
    public string? RecordTypeId { get; init; }

    /// <summary>
    /// Filter conditions applied to records in this view
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filter")]
    public IReadOnlyList<FilterNodeDtoViewDto>? Filter { get; init; }

    /// <summary>
    /// Grouping configuration for records in this view
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grouping")]
    public IReadOnlyList<GroupDto>? Grouping { get; init; }

    /// <summary>
    /// Sorting configuration for records in this view
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sorting")]
    public IReadOnlyList<SortDto>? Sorting { get; init; }

    /// <summary>
    /// View-specific metadata (column widths, date fields, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public ViewMetadataDtoViewDto? Metadata { get; init; }

    /// <summary>
    /// Whether this view is hidden from the view list
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isHidden")]
    public bool? IsHidden { get; init; }

    /// <summary>
    /// Whether this view is publicly shared via a link
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPublicShared")]
    public bool? IsPublicShared { get; init; }

    /// <summary>
    /// Whether this view is restricted (limited access for global/dynamic record types)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isRestricted")]
    public bool? IsRestricted { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ViewDto? other)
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
            && Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && RecordTypeId.ValueEquals(other.RecordTypeId)
            && Filter.ValueEquals(other.Filter)
            && Grouping.ValueEquals(other.Grouping)
            && Sorting.ValueEquals(other.Sorting)
            && Metadata.ValueEquals(other.Metadata)
            && IsHidden.ValueEquals(other.IsHidden)
            && IsPublicShared.ValueEquals(other.IsPublicShared)
            && IsRestricted.ValueEquals(other.IsRestricted)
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
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(RecordTypeId);
        hash.AddValue(Filter);
        hash.AddValue(Grouping);
        hash.AddValue(Sorting);
        hash.AddValue(Metadata);
        hash.AddValue(IsHidden);
        hash.AddValue(IsPublicShared);
        hash.AddValue(IsRestricted);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
