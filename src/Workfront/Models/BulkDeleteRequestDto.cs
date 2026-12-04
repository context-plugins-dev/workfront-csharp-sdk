using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// List of record IDs to delete
/// </summary>
public record BulkDeleteRequestDto
{
    /// <summary>
    /// List of record IDs to delete (max 100)
    /// </summary>
    [JsonPropertyName("ids")]
    [MinLength(0)]
    [MaxLength(100)]
    public required IReadOnlyList<string> Ids
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BulkDeleteRequestDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ids.ValueEquals(other.Ids)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ids);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
