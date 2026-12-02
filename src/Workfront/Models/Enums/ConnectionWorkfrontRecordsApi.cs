using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConnectionWorkfrontRecordsApi>))]
public sealed record ConnectionWorkfrontRecordsApi : OpenStringEnum<ConnectionWorkfrontRecordsApi>
{
    private ConnectionWorkfrontRecordsApi(string value) : base(value)
    {
    }

    public static readonly ConnectionWorkfrontRecordsApi Workfront = new("WORKFRONT");

    public static readonly ConnectionWorkfrontRecordsApi Aem = new("AEM");

    public TResult Match<TResult>(Func<TResult> onWorkfront, Func<TResult> onAem, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Workfront => onWorkfront(),
            _ when this == Aem => onAem(),
            _ => otherwise(Value)
        };

    public void Match(Action onWorkfront, Action onAem, Action<string> otherwise)
    {
        if (this == Workfront) onWorkfront();
        else if (this == Aem) onAem();
        else otherwise(Value);
    }
}
