using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

public record WorkspaceListDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaces")]
    public IReadOnlyList<WorkspaceDto>? Workspaces { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("permission")]
    public Permission? Permission { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
