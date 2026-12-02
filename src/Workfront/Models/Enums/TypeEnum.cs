using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Type of the field. Subject to per-record-type quotas: max 20 PARAGRAPH (long text), max 20 FORMULA, max 30 REFERENCE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed record TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Text = new("TEXT");

    public static readonly TypeEnum Paragraph = new("PARAGRAPH");

    public static readonly TypeEnum Number = new("NUMBER");

    public static readonly TypeEnum Percentage = new("PERCENTAGE");

    public static readonly TypeEnum Currency = new("CURRENCY");

    public static readonly TypeEnum Date = new("DATE");

    public static readonly TypeEnum SingleSelect = new("SINGLE_SELECT");

    public static readonly TypeEnum MultiSelect = new("MULTI_SELECT");

    public static readonly TypeEnum Checkbox = new("CHECKBOX");

    public static readonly TypeEnum Reference = new("REFERENCE");

    public static readonly TypeEnum User = new("USER");

    public static readonly TypeEnum Formula = new("FORMULA");

    public TResult Match<TResult>(Func<TResult> onText,
        Func<TResult> onParagraph,
        Func<TResult> onNumber,
        Func<TResult> onPercentage,
        Func<TResult> onCurrency,
        Func<TResult> onDate,
        Func<TResult> onSingleSelect,
        Func<TResult> onMultiSelect,
        Func<TResult> onCheckbox,
        Func<TResult> onReference,
        Func<TResult> onUser,
        Func<TResult> onFormula,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == Paragraph => onParagraph(),
            _ when this == Number => onNumber(),
            _ when this == Percentage => onPercentage(),
            _ when this == Currency => onCurrency(),
            _ when this == Date => onDate(),
            _ when this == SingleSelect => onSingleSelect(),
            _ when this == MultiSelect => onMultiSelect(),
            _ when this == Checkbox => onCheckbox(),
            _ when this == Reference => onReference(),
            _ when this == User => onUser(),
            _ when this == Formula => onFormula(),
            _ => otherwise(Value)
        };

    public void Match(Action onText,
        Action onParagraph,
        Action onNumber,
        Action onPercentage,
        Action onCurrency,
        Action onDate,
        Action onSingleSelect,
        Action onMultiSelect,
        Action onCheckbox,
        Action onReference,
        Action onUser,
        Action onFormula,
        Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == Paragraph) onParagraph();
        else if (this == Number) onNumber();
        else if (this == Percentage) onPercentage();
        else if (this == Currency) onCurrency();
        else if (this == Date) onDate();
        else if (this == SingleSelect) onSingleSelect();
        else if (this == MultiSelect) onMultiSelect();
        else if (this == Checkbox) onCheckbox();
        else if (this == Reference) onReference();
        else if (this == User) onUser();
        else if (this == Formula) onFormula();
        else otherwise(Value);
    }
}
