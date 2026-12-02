using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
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
    public UserReferenceDto1WorkfrontRecordTypesApi? CreatedBy { get; init; }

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
    /// Name of the view. Maximum 255 characters; cannot be blank. Each record type allows up to 100 personal views.
    /// </summary>
    [JsonPropertyName("name")]
    [StringLength(255, MinimumLength = 0)]
    public required string Name { get; init; }

    /// <summary>
    /// Type of the view (TABLE, TIMELINE, CALENDAR, LIST, GALLERY)
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeWorkfrontPlanningApiVersion2ViewsApi Type { get; init; }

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
    public IReadOnlyList<FilterNodeDto>? Filter { get; init; }

    /// <summary>
    /// Grouping configuration for records in this view
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grouping")]
    public IReadOnlyList<GroupDtoWorkfrontPlanningApiVersion2ViewsApi>? Grouping { get; init; }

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
    public ViewMetadataDto1? Metadata { get; init; }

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
}
