using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Workfront.Core.Extensions;
using Workfront.Core.Models;

namespace Workfront.Models.AnyOf;

/// <summary>
/// A node in the filter tree: either a leaf condition or a nested group
/// </summary>
[JsonConverter(typeof(FilterNodeDtoViewDtoConverter))]
public record FilterNodeDtoViewDto
{
    private readonly Optional<FilterConditionDto> _filterConditionDtoValue;

    private readonly Optional<FilterGroupDto> _filterGroupDtoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private FilterNodeDtoViewDto(Optional<FilterConditionDto> filterConditionDtoValue,
        Optional<FilterGroupDto> filterGroupDtoValue,
        Optional<UnknownArm> unknownValue)
    {
        _filterConditionDtoValue = filterConditionDtoValue;
        _filterGroupDtoValue = filterGroupDtoValue;
        _unknownValue = unknownValue;
    }

    public static FilterNodeDtoViewDto FilterConditionDto(FilterConditionDto value) =>
        new(Optional<FilterConditionDto>.Some(value), default, default);

    public static FilterNodeDtoViewDto FilterGroupDto(FilterGroupDto value) =>
        new(default, Optional<FilterGroupDto>.Some(value), default);

    internal static FilterNodeDtoViewDto Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetFilterConditionDto([NotNullWhen(true)] out FilterConditionDto? value) =>
        _filterConditionDtoValue.TryGetValue(out value);

    public bool TryGetFilterGroupDto([NotNullWhen(true)] out FilterGroupDto? value) =>
        _filterGroupDtoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator FilterNodeDtoViewDto(FilterConditionDto value) => FilterConditionDto(value);

    public static implicit operator FilterNodeDtoViewDto(FilterGroupDto value) => FilterGroupDto(value);

    public TResult Match<TResult>(Func<FilterConditionDto, TResult> onFilterConditionDto,
        Func<FilterGroupDto, TResult> onFilterGroupDto,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFilterConditionDto(out var filterConditionDtoValue) => onFilterConditionDto(
                filterConditionDtoValue),
            _ when TryGetFilterGroupDto(out var filterGroupDtoValue) => onFilterGroupDto(filterGroupDtoValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(FilterNodeDtoViewDto)} holds no value.")
        };

    public void Match(Action<FilterConditionDto> onFilterConditionDto,
        Action<FilterGroupDto> onFilterGroupDto,
        Action<JsonElement> otherwise)
    {
        if (TryGetFilterConditionDto(out var filterConditionDtoValue)) onFilterConditionDto(filterConditionDtoValue);
        else if (TryGetFilterGroupDto(out var filterGroupDtoValue)) onFilterGroupDto(filterGroupDtoValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(FilterNodeDtoViewDto)} holds no value.");
    }

    public virtual bool Equals(FilterNodeDtoViewDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetFilterConditionDto(out var value) => other.TryGetFilterConditionDto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetFilterGroupDto(out var value) => other.TryGetFilterGroupDto(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetFilterConditionDto(out var filterConditionDtoValue))
        {
            hash.Add(0);
            hash.AddValue(filterConditionDtoValue);
        }
        else if (TryGetFilterGroupDto(out var filterGroupDtoValue))
        {
            hash.Add(1);
            hash.AddValue(filterGroupDtoValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class FilterNodeDtoViewDtoConverter : JsonConverter<FilterNodeDtoViewDto>
{
    public override FilterNodeDtoViewDto Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<FilterConditionDto>(root, options, out var filterConditionDtoValue))
        {
            return FilterNodeDtoViewDto.FilterConditionDto(filterConditionDtoValue);
        }
        if (JsonSerializer.TryDeserialize<FilterGroupDto>(root, options, out var filterGroupDtoValue))
        {
            return FilterNodeDtoViewDto.FilterGroupDto(filterGroupDtoValue);
        }
        return FilterNodeDtoViewDto.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, FilterNodeDtoViewDto value, JsonSerializerOptions options)
    {
        if (value.TryGetFilterConditionDto(out var filterConditionDtoValue))
        {
            JsonSerializer.Serialize(writer, filterConditionDtoValue, options);
        }
        else if (value.TryGetFilterGroupDto(out var filterGroupDtoValue))
        {
            JsonSerializer.Serialize(writer, filterGroupDtoValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(FilterNodeDtoViewDto)} contains no valid value to serialize.");
        }
    }
}
