using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DateFormat1>))]
public sealed record DateFormat1 : OpenStringEnum<DateFormat1>
{
    private DateFormat1(string value) : base(value)
    {
    }

    public static readonly DateFormat1 Locale = new("locale");

    public static readonly DateFormat1 Standard = new("standard");

    public static readonly DateFormat1 Friendly = new("friendly");

    public static readonly DateFormat1 European = new("european");

    public static readonly DateFormat1 Iso = new("iso");

    public static readonly DateFormat1 Short = new("short");

    public static readonly DateFormat1 Medium = new("medium");

    public static readonly DateFormat1 Long = new("long");

    public TResult Match<TResult>(Func<TResult> onLocale,
        Func<TResult> onStandard,
        Func<TResult> onFriendly,
        Func<TResult> onEuropean,
        Func<TResult> onIso,
        Func<TResult> onShort,
        Func<TResult> onMedium,
        Func<TResult> onLong,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Locale => onLocale(),
            _ when this == Standard => onStandard(),
            _ when this == Friendly => onFriendly(),
            _ when this == European => onEuropean(),
            _ when this == Iso => onIso(),
            _ when this == Short => onShort(),
            _ when this == Medium => onMedium(),
            _ when this == Long => onLong(),
            _ => otherwise(Value)
        };

    public void Match(Action onLocale,
        Action onStandard,
        Action onFriendly,
        Action onEuropean,
        Action onIso,
        Action onShort,
        Action onMedium,
        Action onLong,
        Action<string> otherwise)
    {
        if (this == Locale) onLocale();
        else if (this == Standard) onStandard();
        else if (this == Friendly) onFriendly();
        else if (this == European) onEuropean();
        else if (this == Iso) onIso();
        else if (this == Short) onShort();
        else if (this == Medium) onMedium();
        else if (this == Long) onLong();
        else otherwise(Value);
    }
}
