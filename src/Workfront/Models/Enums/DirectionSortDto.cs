using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Sort direction (asc or desc). Defaults to asc if omitted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DirectionSortDto>))]
public sealed class DirectionSortDto : OpenStringEnum<DirectionSortDto>
{
    private DirectionSortDto(string value) : base(value)
    {
    }

    public static readonly DirectionSortDto Asc = new("asc");

    public static readonly DirectionSortDto Desc = new("desc");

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
