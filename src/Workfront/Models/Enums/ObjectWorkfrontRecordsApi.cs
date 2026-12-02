using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ObjectWorkfrontRecordsApi>))]
public sealed record ObjectWorkfrontRecordsApi : OpenStringEnum<ObjectWorkfrontRecordsApi>
{
    private ObjectWorkfrontRecordsApi(string value) : base(value)
    {
    }

    public static readonly ObjectWorkfrontRecordsApi Project = new("PROJECT");

    public static readonly ObjectWorkfrontRecordsApi Portfolio = new("PORTFOLIO");

    public static readonly ObjectWorkfrontRecordsApi Program = new("PROGRAM");

    public static readonly ObjectWorkfrontRecordsApi Company = new("COMPANY");

    public static readonly ObjectWorkfrontRecordsApi Group = new("GROUP");

    public static readonly ObjectWorkfrontRecordsApi Asset = new("ASSET");

    public TResult Match<TResult>(Func<TResult> onProject,
        Func<TResult> onPortfolio,
        Func<TResult> onProgram,
        Func<TResult> onCompany,
        Func<TResult> onGroup,
        Func<TResult> onAsset,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Project => onProject(),
            _ when this == Portfolio => onPortfolio(),
            _ when this == Program => onProgram(),
            _ when this == Company => onCompany(),
            _ when this == Group => onGroup(),
            _ when this == Asset => onAsset(),
            _ => otherwise(Value)
        };

    public void Match(Action onProject,
        Action onPortfolio,
        Action onProgram,
        Action onCompany,
        Action onGroup,
        Action onAsset,
        Action<string> otherwise)
    {
        if (this == Project) onProject();
        else if (this == Portfolio) onPortfolio();
        else if (this == Program) onProgram();
        else if (this == Company) onCompany();
        else if (this == Group) onGroup();
        else if (this == Asset) onAsset();
        else otherwise(Value);
    }
}
