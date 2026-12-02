using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DateFormatWorkfrontRecordTypesApi>))]
public sealed record DateFormatWorkfrontRecordTypesApi : OpenStringEnum<DateFormatWorkfrontRecordTypesApi>
{
    private DateFormatWorkfrontRecordTypesApi(string value) : base(value)
    {
    }

    public static readonly DateFormatWorkfrontRecordTypesApi Locale = new("locale");

    public static readonly DateFormatWorkfrontRecordTypesApi Standard = new("standard");

    public static readonly DateFormatWorkfrontRecordTypesApi Friendly = new("friendly");

    public static readonly DateFormatWorkfrontRecordTypesApi European = new("european");

    public static readonly DateFormatWorkfrontRecordTypesApi Iso = new("iso");

    public TResult Match<TResult>(Func<TResult> onLocale,
        Func<TResult> onStandard,
        Func<TResult> onFriendly,
        Func<TResult> onEuropean,
        Func<TResult> onIso,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Locale => onLocale(),
            _ when this == Standard => onStandard(),
            _ when this == Friendly => onFriendly(),
            _ when this == European => onEuropean(),
            _ when this == Iso => onIso(),
            _ => otherwise(Value)
        };

    public void Match(Action onLocale,
        Action onStandard,
        Action onFriendly,
        Action onEuropean,
        Action onIso,
        Action<string> otherwise)
    {
        if (this == Locale) onLocale();
        else if (this == Standard) onStandard();
        else if (this == Friendly) onFriendly();
        else if (this == European) onEuropean();
        else if (this == Iso) onIso();
        else otherwise(Value);
    }
}
