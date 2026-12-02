using System.Text.Json.Serialization;
using Workfront.Core.Models;

namespace Workfront.Models;

public record FieldLookupOptionsDtoWorkfrontRecordTypesApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("referenceFieldId")]
    public string? ReferenceFieldId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollup")]
    public string? Rollup { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceField")]
    public FieldDtoWorkfrontRecordTypesApi? SourceField { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
