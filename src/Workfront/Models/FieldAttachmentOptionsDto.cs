using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Attachment field options
/// </summary>
public record FieldAttachmentOptionsDto
{
    /// <summary>
    /// Whether to display attachment thumbnails
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("showThumbnail")]
    public bool? ShowThumbnail { get; init; }

    /// <summary>
    /// Whether to display attachment titles
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("showTitle")]
    public bool? ShowTitle { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
