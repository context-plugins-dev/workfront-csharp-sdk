using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DateFormatFieldDateOptions>))]
public sealed class DateFormatFieldDateOptions : OpenStringEnum<DateFormatFieldDateOptions>
{
    private DateFormatFieldDateOptions(string value) : base(value)
    {
    }

    public static readonly DateFormatFieldDateOptions Locale = new("locale");

    public static readonly DateFormatFieldDateOptions Standard = new("standard");

    public static readonly DateFormatFieldDateOptions Friendly = new("friendly");

    public static readonly DateFormatFieldDateOptions European = new("european");

    public static readonly DateFormatFieldDateOptions Iso = new("iso");

    public static readonly DateFormatFieldDateOptions Short = new("short");

    public static readonly DateFormatFieldDateOptions Medium = new("medium");

    public static readonly DateFormatFieldDateOptions Long = new("long");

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
