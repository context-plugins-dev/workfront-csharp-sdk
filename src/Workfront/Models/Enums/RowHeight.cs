using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Row height setting for table and calendar views
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RowHeight>))]
public sealed record RowHeight : OpenStringEnum<RowHeight>
{
    private RowHeight(string value) : base(value)
    {
    }

    public static readonly RowHeight Short = new("SHORT");

    public static readonly RowHeight Compact = new("COMPACT");

    public static readonly RowHeight Medium = new("MEDIUM");

    public static readonly RowHeight Tall = new("TALL");

    public static readonly RowHeight FitContent = new("FIT_CONTENT");

    public TResult Match<TResult>(Func<TResult> onShort,
        Func<TResult> onCompact,
        Func<TResult> onMedium,
        Func<TResult> onTall,
        Func<TResult> onFitContent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Short => onShort(),
            _ when this == Compact => onCompact(),
            _ when this == Medium => onMedium(),
            _ when this == Tall => onTall(),
            _ when this == FitContent => onFitContent(),
            _ => otherwise(Value)
        };

    public void Match(Action onShort,
        Action onCompact,
        Action onMedium,
        Action onTall,
        Action onFitContent,
        Action<string> otherwise)
    {
        if (this == Short) onShort();
        else if (this == Compact) onCompact();
        else if (this == Medium) onMedium();
        else if (this == Tall) onTall();
        else if (this == FitContent) onFitContent();
        else otherwise(Value);
    }
}
