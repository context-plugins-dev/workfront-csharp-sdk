using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Filter condition to apply
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FilterConditionVariantOffuqr>))]
public sealed class FilterConditionVariantOffuqr : OpenStringEnum<FilterConditionVariantOffuqr>
{
    private FilterConditionVariantOffuqr(string value) : base(value)
    {
    }

    public static readonly FilterConditionVariantOffuqr Contains = new("CONTAINS");

    public static readonly FilterConditionVariantOffuqr DoesNotContain = new("DOES_NOT_CONTAIN");

    public static readonly FilterConditionVariantOffuqr IsMember = new("IS");

    public static readonly FilterConditionVariantOffuqr IsNot = new("IS_NOT");

    public static readonly FilterConditionVariantOffuqr IsEmpty = new("IS_EMPTY");

    public static readonly FilterConditionVariantOffuqr IsNotEmpty = new("IS_NOT_EMPTY");

    public static readonly FilterConditionVariantOffuqr GreaterThan = new("GREATER_THAN");

    public static readonly FilterConditionVariantOffuqr GreaterThanOrEqual = new("GREATER_THAN_OR_EQUAL");

    public static readonly FilterConditionVariantOffuqr LessThan = new("LESS_THAN");

    public static readonly FilterConditionVariantOffuqr LessThanOrEqual = new("LESS_THAN_OR_EQUAL");

    public static readonly FilterConditionVariantOffuqr IsAfter = new("IS_AFTER");

    public static readonly FilterConditionVariantOffuqr IsBefore = new("IS_BEFORE");

    public static readonly FilterConditionVariantOffuqr IsBetween = new("IS_BETWEEN");

    public static readonly FilterConditionVariantOffuqr IsNotBetween = new("IS_NOT_BETWEEN");

    public static readonly FilterConditionVariantOffuqr IsAnyOf = new("IS_ANY_OF");

    public static readonly FilterConditionVariantOffuqr IsNoneOf = new("IS_NONE_OF");

    public static readonly FilterConditionVariantOffuqr HasAnyOf = new("HAS_ANY_OF");

    public static readonly FilterConditionVariantOffuqr HasAllOf = new("HAS_ALL_OF");

    public static readonly FilterConditionVariantOffuqr HasNoneOf = new("HAS_NONE_OF");

    public static readonly FilterConditionVariantOffuqr IsExactly = new("IS_EXACTLY");

    public TResult Match<TResult>(Func<TResult> onContains,
        Func<TResult> onDoesNotContain,
        Func<TResult> onIsMember,
        Func<TResult> onIsNot,
        Func<TResult> onIsEmpty,
        Func<TResult> onIsNotEmpty,
        Func<TResult> onGreaterThan,
        Func<TResult> onGreaterThanOrEqual,
        Func<TResult> onLessThan,
        Func<TResult> onLessThanOrEqual,
        Func<TResult> onIsAfter,
        Func<TResult> onIsBefore,
        Func<TResult> onIsBetween,
        Func<TResult> onIsNotBetween,
        Func<TResult> onIsAnyOf,
        Func<TResult> onIsNoneOf,
        Func<TResult> onHasAnyOf,
        Func<TResult> onHasAllOf,
        Func<TResult> onHasNoneOf,
        Func<TResult> onIsExactly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Contains => onContains(),
            _ when this == DoesNotContain => onDoesNotContain(),
            _ when this == IsMember => onIsMember(),
            _ when this == IsNot => onIsNot(),
            _ when this == IsEmpty => onIsEmpty(),
            _ when this == IsNotEmpty => onIsNotEmpty(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == GreaterThanOrEqual => onGreaterThanOrEqual(),
            _ when this == LessThan => onLessThan(),
            _ when this == LessThanOrEqual => onLessThanOrEqual(),
            _ when this == IsAfter => onIsAfter(),
            _ when this == IsBefore => onIsBefore(),
            _ when this == IsBetween => onIsBetween(),
            _ when this == IsNotBetween => onIsNotBetween(),
            _ when this == IsAnyOf => onIsAnyOf(),
            _ when this == IsNoneOf => onIsNoneOf(),
            _ when this == HasAnyOf => onHasAnyOf(),
            _ when this == HasAllOf => onHasAllOf(),
            _ when this == HasNoneOf => onHasNoneOf(),
            _ when this == IsExactly => onIsExactly(),
            _ => otherwise(Value)
        };

    public void Match(Action onContains,
        Action onDoesNotContain,
        Action onIsMember,
        Action onIsNot,
        Action onIsEmpty,
        Action onIsNotEmpty,
        Action onGreaterThan,
        Action onGreaterThanOrEqual,
        Action onLessThan,
        Action onLessThanOrEqual,
        Action onIsAfter,
        Action onIsBefore,
        Action onIsBetween,
        Action onIsNotBetween,
        Action onIsAnyOf,
        Action onIsNoneOf,
        Action onHasAnyOf,
        Action onHasAllOf,
        Action onHasNoneOf,
        Action onIsExactly,
        Action<string> otherwise)
    {
        if (this == Contains) onContains();
        else if (this == DoesNotContain) onDoesNotContain();
        else if (this == IsMember) onIsMember();
        else if (this == IsNot) onIsNot();
        else if (this == IsEmpty) onIsEmpty();
        else if (this == IsNotEmpty) onIsNotEmpty();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == GreaterThanOrEqual) onGreaterThanOrEqual();
        else if (this == LessThan) onLessThan();
        else if (this == LessThanOrEqual) onLessThanOrEqual();
        else if (this == IsAfter) onIsAfter();
        else if (this == IsBefore) onIsBefore();
        else if (this == IsBetween) onIsBetween();
        else if (this == IsNotBetween) onIsNotBetween();
        else if (this == IsAnyOf) onIsAnyOf();
        else if (this == IsNoneOf) onIsNoneOf();
        else if (this == HasAnyOf) onHasAnyOf();
        else if (this == HasAllOf) onHasAllOf();
        else if (this == HasNoneOf) onHasNoneOf();
        else if (this == IsExactly) onIsExactly();
        else otherwise(Value);
    }
}
