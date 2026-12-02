using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// External connection type
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Connection>))]
public sealed record Connection : OpenStringEnum<Connection>
{
    private Connection(string value) : base(value)
    {
    }

    public static readonly Connection Workfront = new("WORKFRONT");

    public static readonly Connection Brand = new("BRAND");

    public static readonly Connection Aem = new("AEM");

    public static readonly Connection Intake = new("INTAKE");

    public TResult Match<TResult>(Func<TResult> onWorkfront,
        Func<TResult> onBrand,
        Func<TResult> onAem,
        Func<TResult> onIntake,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Workfront => onWorkfront(),
            _ when this == Brand => onBrand(),
            _ when this == Aem => onAem(),
            _ when this == Intake => onIntake(),
            _ => otherwise(Value)
        };

    public void Match(Action onWorkfront, Action onBrand, Action onAem, Action onIntake, Action<string> otherwise)
    {
        if (this == Workfront) onWorkfront();
        else if (this == Brand) onBrand();
        else if (this == Aem) onAem();
        else if (this == Intake) onIntake();
        else otherwise(Value);
    }
}
