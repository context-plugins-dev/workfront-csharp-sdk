using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Overall bulk operation status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status1>))]
public sealed record Status1 : OpenStringEnum<Status1>
{
    private Status1(string value) : base(value)
    {
    }

    public static readonly Status1 Success = new("success");

    public static readonly Status1 Partial = new("partial");

    public static readonly Status1 Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onSuccess,
        Func<TResult> onPartial,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Partial => onPartial(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onPartial, Action onFailed, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Partial) onPartial();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
