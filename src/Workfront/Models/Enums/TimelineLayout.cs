using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Layout for timeline views: 'stacked' or 'swimlane'
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimelineLayout>))]
public sealed record TimelineLayout : OpenStringEnum<TimelineLayout>
{
    private TimelineLayout(string value) : base(value)
    {
    }

    public static readonly TimelineLayout Stacked = new("stacked");

    public static readonly TimelineLayout Swimlane = new("swimlane");

    public TResult Match<TResult>(Func<TResult> onStacked, Func<TResult> onSwimlane, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Stacked => onStacked(),
            _ when this == Swimlane => onSwimlane(),
            _ => otherwise(Value)
        };

    public void Match(Action onStacked, Action onSwimlane, Action<string> otherwise)
    {
        if (this == Stacked) onStacked();
        else if (this == Swimlane) onSwimlane();
        else otherwise(Value);
    }
}
