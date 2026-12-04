using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

public record RecordDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedBy")]
    public string? UpdatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerId")]
    public string? CustomerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imsOrgId")]
    public string? ImsOrgId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordTypeId")]
    public string? RecordTypeId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? Data
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordExternalOptions")]
    public RecordExternalOptions? RecordExternalOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thumbnailUrl")]
    public string? ThumbnailUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coverImage")]
    public CoverImage? CoverImage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecordDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && CustomerId.ValueEquals(other.CustomerId)
            && ImsOrgId.ValueEquals(other.ImsOrgId)
            && RecordTypeId.ValueEquals(other.RecordTypeId)
            && Data.ValueEquals(other.Data)
            && RecordExternalOptions.ValueEquals(other.RecordExternalOptions)
            && ThumbnailUrl.ValueEquals(other.ThumbnailUrl)
            && CoverImage.ValueEquals(other.CoverImage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedBy);
        hash.AddValue(UpdatedAt);
        hash.AddValue(CustomerId);
        hash.AddValue(ImsOrgId);
        hash.AddValue(RecordTypeId);
        hash.AddValue(Data);
        hash.AddValue(RecordExternalOptions);
        hash.AddValue(ThumbnailUrl);
        hash.AddValue(CoverImage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
