using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Role to assign to the subject
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Role1>))]
public sealed record Role1 : OpenStringEnum<Role1>
{
    private Role1(string value) : base(value)
    {
    }

    public static readonly Role1 Viewer = new("viewer");

    public static readonly Role1 Editor = new("editor");

    public static readonly Role1 Manager = new("manager");

    public TResult Match<TResult>(Func<TResult> onViewer,
        Func<TResult> onEditor,
        Func<TResult> onManager,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Viewer => onViewer(),
            _ when this == Editor => onEditor(),
            _ when this == Manager => onManager(),
            _ => otherwise(Value)
        };

    public void Match(Action onViewer, Action onEditor, Action onManager, Action<string> otherwise)
    {
        if (this == Viewer) onViewer();
        else if (this == Editor) onEditor();
        else if (this == Manager) onManager();
        else otherwise(Value);
    }
}
