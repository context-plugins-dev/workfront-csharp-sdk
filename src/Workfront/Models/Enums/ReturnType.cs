using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Return type of the formula
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReturnType>))]
public sealed record ReturnType : OpenStringEnum<ReturnType>
{
    private ReturnType(string value) : base(value)
    {
    }

    public static readonly ReturnType Date = new("DATE");

    public static readonly ReturnType Datetime = new("DATETIME");

    public static readonly ReturnType Number = new("NUMBER");

    public static readonly ReturnType Percentage = new("PERCENTAGE");

    public static readonly ReturnType Currency = new("CURRENCY");

    public static readonly ReturnType Text = new("TEXT");

    public static readonly ReturnType TextArray = new("TEXT_ARRAY");

    public TResult Match<TResult>(Func<TResult> onDate,
        Func<TResult> onDatetime,
        Func<TResult> onNumber,
        Func<TResult> onPercentage,
        Func<TResult> onCurrency,
        Func<TResult> onText,
        Func<TResult> onTextArray,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Date => onDate(),
            _ when this == Datetime => onDatetime(),
            _ when this == Number => onNumber(),
            _ when this == Percentage => onPercentage(),
            _ when this == Currency => onCurrency(),
            _ when this == Text => onText(),
            _ when this == TextArray => onTextArray(),
            _ => otherwise(Value)
        };

    public void Match(Action onDate,
        Action onDatetime,
        Action onNumber,
        Action onPercentage,
        Action onCurrency,
        Action onText,
        Action onTextArray,
        Action<string> otherwise)
    {
        if (this == Date) onDate();
        else if (this == Datetime) onDatetime();
        else if (this == Number) onNumber();
        else if (this == Percentage) onPercentage();
        else if (this == Currency) onCurrency();
        else if (this == Text) onText();
        else if (this == TextArray) onTextArray();
        else otherwise(Value);
    }
}
