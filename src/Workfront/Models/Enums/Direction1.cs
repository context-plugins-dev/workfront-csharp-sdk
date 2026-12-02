using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Sort direction (asc or desc). Defaults to asc if omitted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Direction1>))]
public sealed record Direction1 : OpenStringEnum<Direction1>
{
    private Direction1(string value) : base(value)
    {
    }

    public static readonly Direction1 Asc = new("asc");

    public static readonly Direction1 Desc = new("desc");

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
