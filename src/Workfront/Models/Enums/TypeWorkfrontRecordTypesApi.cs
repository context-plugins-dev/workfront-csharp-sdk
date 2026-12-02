using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Type of the authorization subject
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeWorkfrontRecordTypesApi>))]
public sealed record TypeWorkfrontRecordTypesApi : OpenStringEnum<TypeWorkfrontRecordTypesApi>
{
    private TypeWorkfrontRecordTypesApi(string value) : base(value)
    {
    }

    public static readonly TypeWorkfrontRecordTypesApi MaestroWorkspace = new("maestro/workspace");

    public static readonly TypeWorkfrontRecordTypesApi MaestroPublicWorkspace = new("maestro/public_workspace");

    public static readonly TypeWorkfrontRecordTypesApi MaestroRecordtype = new("maestro/recordtype");

    public static readonly TypeWorkfrontRecordTypesApi MaestroRecord = new("maestro/record");

    public static readonly TypeWorkfrontRecordTypesApi RedrockUser = new("redrock/user");

    public static readonly TypeWorkfrontRecordTypesApi RedrockGroup = new("redrock/group");

    public static readonly TypeWorkfrontRecordTypesApi RedrockCmpy = new("redrock/cmpy");

    public static readonly TypeWorkfrontRecordTypesApi RedrockCust = new("redrock/cust");

    public static readonly TypeWorkfrontRecordTypesApi RedrockTeamob = new("redrock/teamob");

    public static readonly TypeWorkfrontRecordTypesApi RedrockRole = new("redrock/role");

    public static readonly TypeWorkfrontRecordTypesApi ImsUser = new("ims/user");

    public static readonly TypeWorkfrontRecordTypesApi Member = new("member");

    public static readonly TypeWorkfrontRecordTypesApi Groupmember = new("groupmember");

    public static readonly TypeWorkfrontRecordTypesApi MaestroView = new("maestro/view");

    public static readonly TypeWorkfrontRecordTypesApi MaestroDynamicRecordtype = new("maestro/dynamic_recordtype");

    public static readonly TypeWorkfrontRecordTypesApi MaestroField = new("maestro/field");

    public TResult Match<TResult>(Func<TResult> onMaestroWorkspace,
        Func<TResult> onMaestroPublicWorkspace,
        Func<TResult> onMaestroRecordtype,
        Func<TResult> onMaestroRecord,
        Func<TResult> onRedrockUser,
        Func<TResult> onRedrockGroup,
        Func<TResult> onRedrockCmpy,
        Func<TResult> onRedrockCust,
        Func<TResult> onRedrockTeamob,
        Func<TResult> onRedrockRole,
        Func<TResult> onImsUser,
        Func<TResult> onMember,
        Func<TResult> onGroupmember,
        Func<TResult> onMaestroView,
        Func<TResult> onMaestroDynamicRecordtype,
        Func<TResult> onMaestroField,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MaestroWorkspace => onMaestroWorkspace(),
            _ when this == MaestroPublicWorkspace => onMaestroPublicWorkspace(),
            _ when this == MaestroRecordtype => onMaestroRecordtype(),
            _ when this == MaestroRecord => onMaestroRecord(),
            _ when this == RedrockUser => onRedrockUser(),
            _ when this == RedrockGroup => onRedrockGroup(),
            _ when this == RedrockCmpy => onRedrockCmpy(),
            _ when this == RedrockCust => onRedrockCust(),
            _ when this == RedrockTeamob => onRedrockTeamob(),
            _ when this == RedrockRole => onRedrockRole(),
            _ when this == ImsUser => onImsUser(),
            _ when this == Member => onMember(),
            _ when this == Groupmember => onGroupmember(),
            _ when this == MaestroView => onMaestroView(),
            _ when this == MaestroDynamicRecordtype => onMaestroDynamicRecordtype(),
            _ when this == MaestroField => onMaestroField(),
            _ => otherwise(Value)
        };

    public void Match(Action onMaestroWorkspace,
        Action onMaestroPublicWorkspace,
        Action onMaestroRecordtype,
        Action onMaestroRecord,
        Action onRedrockUser,
        Action onRedrockGroup,
        Action onRedrockCmpy,
        Action onRedrockCust,
        Action onRedrockTeamob,
        Action onRedrockRole,
        Action onImsUser,
        Action onMember,
        Action onGroupmember,
        Action onMaestroView,
        Action onMaestroDynamicRecordtype,
        Action onMaestroField,
        Action<string> otherwise)
    {
        if (this == MaestroWorkspace) onMaestroWorkspace();
        else if (this == MaestroPublicWorkspace) onMaestroPublicWorkspace();
        else if (this == MaestroRecordtype) onMaestroRecordtype();
        else if (this == MaestroRecord) onMaestroRecord();
        else if (this == RedrockUser) onRedrockUser();
        else if (this == RedrockGroup) onRedrockGroup();
        else if (this == RedrockCmpy) onRedrockCmpy();
        else if (this == RedrockCust) onRedrockCust();
        else if (this == RedrockTeamob) onRedrockTeamob();
        else if (this == RedrockRole) onRedrockRole();
        else if (this == ImsUser) onImsUser();
        else if (this == Member) onMember();
        else if (this == Groupmember) onGroupmember();
        else if (this == MaestroView) onMaestroView();
        else if (this == MaestroDynamicRecordtype) onMaestroDynamicRecordtype();
        else if (this == MaestroField) onMaestroField();
        else otherwise(Value);
    }
}
