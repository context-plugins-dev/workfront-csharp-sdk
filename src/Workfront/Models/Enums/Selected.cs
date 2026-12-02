using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Selected>))]
public sealed record Selected : OpenStringEnum<Selected>
{
    private Selected(string value) : base(value)
    {
    }

    public static readonly Selected RecordType = new("RECORD_TYPE");

    public static readonly Selected Record = new("RECORD");

    public static readonly Selected Field = new("FIELD");

    public static readonly Selected Group = new("GROUP");

    public static readonly Selected Filter = new("FILTER");

    public static readonly Selected None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onRecordType,
        Func<TResult> onRecord,
        Func<TResult> onField,
        Func<TResult> onGroup,
        Func<TResult> onFilter,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RecordType => onRecordType(),
            _ when this == Record => onRecord(),
            _ when this == Field => onField(),
            _ when this == Group => onGroup(),
            _ when this == Filter => onFilter(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onRecordType,
        Action onRecord,
        Action onField,
        Action onGroup,
        Action onFilter,
        Action onNone,
        Action<string> otherwise)
    {
        if (this == RecordType) onRecordType();
        else if (this == Record) onRecord();
        else if (this == Field) onField();
        else if (this == Group) onGroup();
        else if (this == Filter) onFilter();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
