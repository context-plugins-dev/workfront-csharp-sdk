using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Snapshot of the field metadata at the time of the change
/// </summary>
public record FieldSnapshotDtoCellValueDto
{
    /// <summary>
    /// ID of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Type of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// Display name of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// Description of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Whether the field has a configuration error
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasError")]
    public bool? HasError { get; init; }

    /// <summary>
    /// Options for single-select or multi-select fields
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public IReadOnlyList<FieldOptionDto>? Options { get; init; }

    /// <summary>
    /// Date-specific configuration options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateOptions")]
    public FieldDateOptionsDtoFieldSnapshotDto? DateOptions { get; init; }

    /// <summary>
    /// Number-specific configuration options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOptions")]
    public FieldNumberOptionsDtoFieldSnapshotDto? NumberOptions { get; init; }

    /// <summary>
    /// User-specific configuration options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userOptions")]
    public FieldUserOptionsDtoFieldSnapshotDto? UserOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldSnapshotDtoCellValueDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Type.ValueEquals(other.Type)
            && DisplayName.ValueEquals(other.DisplayName)
            && Description.ValueEquals(other.Description)
            && HasError.ValueEquals(other.HasError)
            && Options.ValueEquals(other.Options)
            && DateOptions.ValueEquals(other.DateOptions)
            && NumberOptions.ValueEquals(other.NumberOptions)
            && UserOptions.ValueEquals(other.UserOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Type);
        hash.AddValue(DisplayName);
        hash.AddValue(Description);
        hash.AddValue(HasError);
        hash.AddValue(Options);
        hash.AddValue(DateOptions);
        hash.AddValue(NumberOptions);
        hash.AddValue(UserOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
