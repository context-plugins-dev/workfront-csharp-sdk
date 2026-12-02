using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// OPEN (all workspace contributors can edit new records) or RESTRICTED (only the creator + selected subjects can edit; inheritance of edit access disabled)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed record Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode Open = new("OPEN");

    public static readonly Mode Restricted = new("RESTRICTED");

    public TResult Match<TResult>(Func<TResult> onOpen, Func<TResult> onRestricted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Restricted => onRestricted(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen, Action onRestricted, Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Restricted) onRestricted();
        else otherwise(Value);
    }
}
