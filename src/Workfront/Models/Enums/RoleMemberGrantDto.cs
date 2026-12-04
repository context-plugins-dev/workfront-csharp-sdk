using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Role to assign to the subject
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoleMemberGrantDto>))]
public sealed class RoleMemberGrantDto : OpenStringEnum<RoleMemberGrantDto>
{
    private RoleMemberGrantDto(string value) : base(value)
    {
    }

    public static readonly RoleMemberGrantDto Viewer = new("viewer");

    public static readonly RoleMemberGrantDto Editor = new("editor");

    public static readonly RoleMemberGrantDto Manager = new("manager");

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
