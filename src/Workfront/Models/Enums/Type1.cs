using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Type of the subject
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type1>))]
public sealed record Type1 : OpenStringEnum<Type1>
{
    private Type1(string value) : base(value)
    {
    }

    public static readonly Type1 User = new("USER");

    public static readonly Type1 Group = new("GROUP");

    public static readonly Type1 Team = new("TEAM");

    public static readonly Type1 Role = new("ROLE");

    public static readonly Type1 Company = new("COMPANY");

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
