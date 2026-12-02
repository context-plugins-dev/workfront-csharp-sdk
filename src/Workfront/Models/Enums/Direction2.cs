using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Sort direction for the grouped values (asc or desc). Defaults to asc if omitted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Direction2>))]
public sealed record Direction2 : OpenStringEnum<Direction2>
{
    private Direction2(string value) : base(value)
    {
    }

    public static readonly Direction2 Asc = new("asc");

    public static readonly Direction2 Desc = new("desc");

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
