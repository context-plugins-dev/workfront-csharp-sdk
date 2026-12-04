using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Type of the subject
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypePermissionSubjectDto>))]
public sealed class TypePermissionSubjectDto : OpenStringEnum<TypePermissionSubjectDto>
{
    private TypePermissionSubjectDto(string value) : base(value)
    {
    }

    public static readonly TypePermissionSubjectDto User = new("USER");

    public static readonly TypePermissionSubjectDto Group = new("GROUP");

    public static readonly TypePermissionSubjectDto Team = new("TEAM");

    public static readonly TypePermissionSubjectDto Role = new("ROLE");

    public static readonly TypePermissionSubjectDto Company = new("COMPANY");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onGroup,
        Func<TResult> onTeam,
        Func<TResult> onRole,
        Func<TResult> onCompany,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Group => onGroup(),
            _ when this == Team => onTeam(),
            _ when this == Role => onRole(),
            _ when this == Company => onCompany(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser,
        Action onGroup,
        Action onTeam,
        Action onRole,
        Action onCompany,
        Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Group) onGroup();
        else if (this == Team) onTeam();
        else if (this == Role) onRole();
        else if (this == Company) onCompany();
        else otherwise(Value);
    }
}
