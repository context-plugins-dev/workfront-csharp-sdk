using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models;

/// <summary>
/// External options for external references
/// </summary>
public record FieldReferenceExternalOptionsDtoFieldReferenceOptionsDto
{
    /// <summary>
    /// Connection name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionName")]
    public string? ConnectionName { get; init; }

    /// <summary>
    /// Object name in the external system
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectName")]
    public string? ObjectName { get; init; }

    /// <summary>
    /// Connection-specific options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionOptions")]
    public IReadOnlyDictionary<string, string>? ConnectionOptions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldReferenceExternalOptionsDtoFieldReferenceOptionsDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectionName.ValueEquals(other.ConnectionName)
            && ObjectName.ValueEquals(other.ObjectName)
            && ConnectionOptions.ValueEquals(other.ConnectionOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectionName);
        hash.AddValue(ObjectName);
        hash.AddValue(ConnectionOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
