using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TimeFormatWorkfrontRecordTypesApi>))]
public sealed record TimeFormatWorkfrontRecordTypesApi : OpenStringEnum<TimeFormatWorkfrontRecordTypesApi>
{
    private TimeFormatWorkfrontRecordTypesApi(string value) : base(value)
    {
    }

    public static readonly TimeFormatWorkfrontRecordTypesApi H12 = new("h12");

    public static readonly TimeFormatWorkfrontRecordTypesApi H24 = new("h24");

    public TResult Match<TResult>(Func<TResult> onH12, Func<TResult> onH24, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == H12 => onH12(),
            _ when this == H24 => onH24(),
            _ => otherwise(Value)
        };

    public void Match(Action onH12, Action onH24, Action<string> otherwise)
    {
        if (this == H12) onH12();
        else if (this == H24) onH24();
        else otherwise(Value);
    }
}
