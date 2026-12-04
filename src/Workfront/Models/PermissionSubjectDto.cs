using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// A subject (user/group/team/role/company) granted explicit edit access in a RESTRICTED rule
/// </summary>
public record PermissionSubjectDto
{
    /// <summary>
    /// Identifier of the subject
    /// </summary>
    [JsonPropertyName("id")]
    [MinLength(1)]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of the subject
    /// </summary>
    [JsonPropertyName("type")]
    public required TypePermissionSubjectDto Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Display name of the subject, resolved from Redrock at read time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
