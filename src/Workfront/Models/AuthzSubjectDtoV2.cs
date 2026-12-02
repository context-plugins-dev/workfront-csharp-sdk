using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// Authorization subject reference (user, group, team, etc.)
/// </summary>
public record AuthzSubjectDtoV2
{
    /// <summary>
    /// Type of the authorization subject
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeWorkfrontRecordTypesApi? Type { get; init; }

    /// <summary>
    /// ID of the authorization subject
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
