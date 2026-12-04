using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// A subject to revoke permissions from
/// </summary>
public record MemberRevokeDto
{
    /// <summary>
    /// ID of the subject to revoke access from
    /// </summary>
    [JsonPropertyName("subjectId")]
    [MinLength(1)]
    public required string SubjectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of the subject
    /// </summary>
    [JsonPropertyName("subjectType")]
    public required SubjectType SubjectType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
