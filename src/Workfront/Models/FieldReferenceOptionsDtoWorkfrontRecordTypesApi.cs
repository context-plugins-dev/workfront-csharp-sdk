using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

public record FieldReferenceOptionsDtoWorkfrontRecordTypesApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("multiple")]
    public bool? Multiple { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordTypeId")]
    public string? RecordTypeId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isExternal")]
    public bool? IsExternal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalOptions")]
    public FieldReferenceExternalOptionsDtoWorkfrontRecordTypesApi? ExternalOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? Filters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookupFields")]
    public IReadOnlyList<FieldReferenceLookupFieldDtoWorkfrontRecordTypesApi>? LookupFields { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldReferenceOptionsDtoWorkfrontRecordTypesApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Multiple.ValueEquals(other.Multiple)
            && RecordTypeId.ValueEquals(other.RecordTypeId)
            && IsExternal.ValueEquals(other.IsExternal)
            && ExternalOptions.ValueEquals(other.ExternalOptions)
            && Filters.ValueEquals(other.Filters)
            && LookupFields.ValueEquals(other.LookupFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Multiple);
        hash.AddValue(RecordTypeId);
        hash.AddValue(IsExternal);
        hash.AddValue(ExternalOptions);
        hash.AddValue(Filters);
        hash.AddValue(LookupFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
