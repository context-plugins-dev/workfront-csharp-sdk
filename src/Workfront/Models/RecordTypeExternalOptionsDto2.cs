using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// External options for external record types
/// </summary>
public record RecordTypeExternalOptionsDto2
{
    /// <summary>
    /// External connection type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connection")]
    public Connection? Connection { get; init; }

    /// <summary>
    /// External object type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("object")]
    public ObjectEnum? Object { get; init; }

    /// <summary>
    /// Field mappings between external and internal fields
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fields")]
    public IReadOnlyDictionary<string, string>? Fields { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
