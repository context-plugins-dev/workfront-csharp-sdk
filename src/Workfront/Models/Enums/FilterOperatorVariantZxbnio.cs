using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Logical operator to combine conditions
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FilterOperatorVariantZxbnio>))]
public sealed class FilterOperatorVariantZxbnio : OpenStringEnum<FilterOperatorVariantZxbnio>
{
    private FilterOperatorVariantZxbnio(string value) : base(value)
    {
    }

    public static readonly FilterOperatorVariantZxbnio And = new("AND");

    public static readonly FilterOperatorVariantZxbnio Or = new("OR");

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
