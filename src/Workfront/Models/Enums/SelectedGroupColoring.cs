using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SelectedGroupColoring>))]
public sealed class SelectedGroupColoring : OpenStringEnum<SelectedGroupColoring>
{
    private SelectedGroupColoring(string value) : base(value)
    {
    }

    public static readonly SelectedGroupColoring Default = new("DEFAULT");

    public static readonly SelectedGroupColoring Field = new("FIELD");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onField, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Field => onField(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onField, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Field) onField();
        else otherwise(Value);
    }
}
