using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Per-item operation status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed record Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Success = new("success");

    public static readonly Status Error = new("error");

    public TResult Match<TResult>(Func<TResult> onSuccess, Func<TResult> onError, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onError, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
