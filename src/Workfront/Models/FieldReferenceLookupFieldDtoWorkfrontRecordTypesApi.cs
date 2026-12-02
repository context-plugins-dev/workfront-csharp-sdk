using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

public record FieldReferenceLookupFieldDtoWorkfrontRecordTypesApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldId")]
    public string? FieldId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollup")]
    public string? Rollup { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
