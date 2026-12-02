using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Set wildcard access mode for a record. Only valid for records.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Wildcard>))]
public sealed record Wildcard : OpenStringEnum<Wildcard>
{
    private Wildcard(string value) : base(value)
    {
    }

    public static readonly Wildcard SelectedUsersOnly = new("SELECTED_USERS_ONLY");

    public static readonly Wildcard EveryoneInWorkspace = new("EVERYONE_IN_WORKSPACE");

    public TResult Match<TResult>(Func<TResult> onSelectedUsersOnly,
        Func<TResult> onEveryoneInWorkspace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SelectedUsersOnly => onSelectedUsersOnly(),
            _ when this == EveryoneInWorkspace => onEveryoneInWorkspace(),
            _ => otherwise(Value)
        };

    public void Match(Action onSelectedUsersOnly, Action onEveryoneInWorkspace, Action<string> otherwise)
    {
        if (this == SelectedUsersOnly) onSelectedUsersOnly();
        else if (this == EveryoneInWorkspace) onEveryoneInWorkspace();
        else otherwise(Value);
    }
}
