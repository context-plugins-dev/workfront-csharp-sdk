using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// List of record IDs to delete
/// </summary>
public record BulkDeleteRequestDto
{
    /// <summary>
    /// List of record IDs to delete (max 100)
    /// </summary>
    [JsonPropertyName("ids")]
    [MinLength(0)]
    [MaxLength(100)]
    public required IReadOnlyList<string> Ids { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
