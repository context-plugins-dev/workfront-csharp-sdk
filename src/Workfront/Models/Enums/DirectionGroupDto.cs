using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Sort direction for the grouped values (asc or desc). Defaults to asc if omitted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DirectionGroupDto>))]
public sealed class DirectionGroupDto : OpenStringEnum<DirectionGroupDto>
{
    private DirectionGroupDto(string value) : base(value)
    {
    }

    public static readonly DirectionGroupDto Asc = new("asc");

    public static readonly DirectionGroupDto Desc = new("desc");

    public TResult Match<TResult>(Func<TResult> onAsc, Func<TResult> onDesc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Asc => onAsc(),
            _ when this == Desc => onDesc(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsc, Action onDesc, Action<string> otherwise)
    {
        if (this == Asc) onAsc();
        else if (this == Desc) onDesc();
        else otherwise(Value);
    }
}
