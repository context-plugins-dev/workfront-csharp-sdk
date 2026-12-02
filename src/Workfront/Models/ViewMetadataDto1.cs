using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// View-specific metadata (column widths, date fields, etc.)
/// </summary>
public record ViewMetadataDto1
{
    /// <summary>
    /// Type of the view metadata (should match view type)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// Whether to show thumbnail images in the view
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("showThumbnail")]
    public bool? ShowThumbnail { get; init; }

    /// <summary>
    /// Whether to show record coloring in the view
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("showRecordColoring")]
    public bool? ShowRecordColoring { get; init; }

    /// <summary>
    /// Column metadata for table views (visibility and width)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("columnMetadata")]
    public IReadOnlyList<ColumnMetadata>? ColumnMetadata { get; init; }

    /// <summary>
    /// New column metadata for table views (visible fields only)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("newColumnMetadata")]
    public IReadOnlyList<ColumnMetadata>? NewColumnMetadata { get; init; }

    /// <summary>
    /// Custom row order for table views (deprecated)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rowOrder")]
    public IReadOnlyList<string>? RowOrder { get; init; }

    /// <summary>
    /// Field ID of the start date field (required for timeline and calendar views)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startDateKey")]
    public string? StartDateKey { get; init; }

    /// <summary>
    /// Field ID of the end date field (for timeline and calendar views)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endDateKey")]
    public string? EndDateKey { get; init; }

    /// <summary>
    /// Timeline scale type for timeline views
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timelineScale")]
    public TimelineScale? TimelineScale { get; init; }

    /// <summary>
    /// Field IDs to display on timeline bars or calendar cards
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardFieldIds")]
    public IReadOnlyList<string>? CardFieldIds { get; init; }

    /// <summary>
    /// Coloring configuration for conditional formatting
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coloring")]
    public Coloring2? Coloring { get; init; }

    /// <summary>
    /// Row height setting for table and calendar views
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rowHeight")]
    public RowHeight? RowHeight { get; init; }

    /// <summary>
    /// Whether to truncate record content in timeline views
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("truncateRecordContent")]
    public bool? TruncateRecordContent { get; init; }

    /// <summary>
    /// Layout for timeline views: 'stacked' or 'swimlane'
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timelineLayout")]
    public TimelineLayout? TimelineLayout { get; init; }

    /// <summary>
    /// Dynamic field metadata for global/dynamic record types
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dynamicFieldMetadata")]
    public DynamicFieldMetadataDto? DynamicFieldMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
