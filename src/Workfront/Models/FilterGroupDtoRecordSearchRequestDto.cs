using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;
using Workfront.Models.AnyOf;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// Filter criteria using the composite filter pattern. Supports recursive AND/OR nesting with strongly-typed conditions.
/// </summary>
public record FilterGroupDtoRecordSearchRequestDto
{
    /// <summary>
    /// ID or alias of the field to filter on
    /// </summary>
    [JsonPropertyName("fieldId")]
    [MinLength(1)]
    public required string FieldId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Filter condition to apply
    /// </summary>
    [JsonPropertyName("condition")]
    public required FilterConditionVariantOffuqr Condition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Value to compare against. Omit for unary conditions (IS_EMPTY, IS_NOT_EMPTY). Use an array for range conditions (IS_BETWEEN) or multi-value conditions (IS_ANY_OF). For People fields (USER, CREATED_BY, UPDATED_BY, APPROVED_BY), by default plain string values are interpreted as Adobe IMS user IDs when the customer is IMS-migrated; otherwise they are interpreted as Workfront user IDs. To explicitly set the ID type and avoid ambiguity, pass a typed object such as {"id":"63e3b13000078c1795146248182d15dc","idType":"WF"} (use "idType":"IMS" for Adobe IMS IDs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public JsonElement? Value { get; init; }

    /// <summary>
    /// When true, values for REFERENCE fields are treated as external connection IDs and resolved to internal record IDs before the search executes. Only valid for external REFERENCE fields (isExternal=true).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchExternalId")]
    public bool? MatchExternalId { get; init; }

    /// <summary>
    /// Logical operator to combine conditions
    /// </summary>
    [JsonPropertyName("operator")]
    public required FilterOperatorVariantZxbnio Operator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of filter nodes: leaf conditions or nested groups
    /// </summary>
    [JsonPropertyName("conditions")]
    [MinLength(1)]
    public required IReadOnlyList<FilterNodeDto> Conditions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FilterGroupDtoRecordSearchRequestDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FieldId.ValueEquals(other.FieldId)
            && Condition.ValueEquals(other.Condition)
            && Value.ValueEquals(other.Value)
            && MatchExternalId.ValueEquals(other.MatchExternalId)
            && Operator.ValueEquals(other.Operator)
            && Conditions.ValueEquals(other.Conditions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FieldId);
        hash.AddValue(Condition);
        hash.AddValue(Value);
        hash.AddValue(MatchExternalId);
        hash.AddValue(Operator);
        hash.AddValue(Conditions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
