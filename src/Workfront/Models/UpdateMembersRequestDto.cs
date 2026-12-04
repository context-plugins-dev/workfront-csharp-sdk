using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;
using Workfront.Models.Enums;

namespace Workfront.Models;

/// <summary>
/// Bulk grant, update, and revoke operations for resource members
/// </summary>
public record UpdateMembersRequestDto
{
    /// <summary>
    /// Members to grant new access to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grant")]
    public IReadOnlyList<MemberGrantDto>? Grant { get; init; }

    /// <summary>
    /// Members whose existing role should be changed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("update")]
    public IReadOnlyList<MemberGrantDto>? Update { get; init; }

    /// <summary>
    /// Members to revoke all access from
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revoke")]
    public IReadOnlyList<MemberRevokeDto>? Revoke { get; init; }

    /// <summary>
    /// Set inheritance for a record-type (true=inherited, false=view-only). Only valid for record-types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inheritViewOnly")]
    public bool? InheritViewOnly { get; init; }

    /// <summary>
    /// Set wildcard access mode for a record. Only valid for records.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wildcard")]
    public Wildcard? Wildcard { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateMembersRequestDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Grant.ValueEquals(other.Grant)
            && Update.ValueEquals(other.Update)
            && Revoke.ValueEquals(other.Revoke)
            && InheritViewOnly.ValueEquals(other.InheritViewOnly)
            && Wildcard.ValueEquals(other.Wildcard)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Grant);
        hash.AddValue(Update);
        hash.AddValue(Revoke);
        hash.AddValue(InheritViewOnly);
        hash.AddValue(Wildcard);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
