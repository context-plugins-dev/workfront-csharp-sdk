using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Logical operator for combining filter conditions
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FilterOperator>))]
public sealed record FilterOperator : OpenStringEnum<FilterOperator>
{
    private FilterOperator(string value) : base(value)
    {
    }

    public static readonly FilterOperator And = new("AND");

    public static readonly FilterOperator Or = new("OR");

    public TResult Match<TResult>(Func<TResult> onAnd, Func<TResult> onOr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == And => onAnd(),
            _ when this == Or => onOr(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnd, Action onOr, Action<string> otherwise)
    {
        if (this == And) onAnd();
        else if (this == Or) onOr();
        else otherwise(Value);
    }
}
