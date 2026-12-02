using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Permission>))]
public sealed record Permission : OpenStringEnum<Permission>
{
    private Permission(string value) : base(value)
    {
    }

    public static readonly Permission Manage = new("manage");

    public static readonly Permission Edit = new("edit");

    public static readonly Permission View = new("view");

    public static readonly Permission None = new("none");

    public TResult Match<TResult>(Func<TResult> onManage,
        Func<TResult> onEdit,
        Func<TResult> onView,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Manage => onManage(),
            _ when this == Edit => onEdit(),
            _ when this == View => onView(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onManage, Action onEdit, Action onView, Action onNone, Action<string> otherwise)
    {
        if (this == Manage) onManage();
        else if (this == Edit) onEdit();
        else if (this == View) onView();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
