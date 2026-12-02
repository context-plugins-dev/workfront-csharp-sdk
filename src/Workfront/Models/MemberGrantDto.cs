using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// A subject and role to grant or update on a resource
/// </summary>
public record MemberGrantDto
{
    /// <summary>
    /// ID of the user, group, team, role, or company
    /// </summary>
    [JsonPropertyName("subjectId")]
    [MinLength(1)]
    public required string SubjectId { get; init; }

    /// <summary>
    /// Type of the subject
    /// </summary>
    [JsonPropertyName("subjectType")]
    public required SubjectType SubjectType { get; init; }

    /// <summary>
    /// Role to assign to the subject
    /// </summary>
    [JsonPropertyName("role")]
    public required Role1 Role { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
