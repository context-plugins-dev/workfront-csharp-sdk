using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Request body for dismissing access requests
/// </summary>
public record DeleteAccessRequestsDto
{
    /// <summary>
    /// IDs of access requests to dismiss
    /// </summary>
    [JsonPropertyName("requestIds")]
    [MinLength(1)]
    public required IReadOnlyList<string> RequestIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
