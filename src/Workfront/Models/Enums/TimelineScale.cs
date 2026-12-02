using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Timeline scale type for timeline views
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimelineScale>))]
public sealed record TimelineScale : OpenStringEnum<TimelineScale>
{
    private TimelineScale(string value) : base(value)
    {
    }

    public static readonly TimelineScale Year = new("YEAR");

    public static readonly TimelineScale Quarter = new("QUARTER");

    public static readonly TimelineScale Month = new("MONTH");

    public static readonly TimelineScale Week = new("WEEK");

    public TResult Match<TResult>(Func<TResult> onYear,
        Func<TResult> onQuarter,
        Func<TResult> onMonth,
        Func<TResult> onWeek,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Year => onYear(),
            _ when this == Quarter => onQuarter(),
            _ when this == Month => onMonth(),
            _ when this == Week => onWeek(),
            _ => otherwise(Value)
        };

    public void Match(Action onYear, Action onQuarter, Action onMonth, Action onWeek, Action<string> otherwise)
    {
        if (this == Year) onYear();
        else if (this == Quarter) onQuarter();
        else if (this == Month) onMonth();
        else if (this == Week) onWeek();
        else otherwise(Value);
    }
}
