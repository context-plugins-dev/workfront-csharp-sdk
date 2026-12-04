using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// Request body for dismissing access requests
/// </summary>
public record DeleteAccessRequestsDto
{
    /// <summary>
    /// IDs of access requests to dismiss
    /// </summary>
    [JsonPropertyName("requestIds")]
    [MinLength(1)]
    public required IReadOnlyList<string> RequestIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteAccessRequestsDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RequestIds.ValueEquals(other.RequestIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RequestIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
