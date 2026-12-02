using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// External object type
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ObjectEnum>))]
public sealed record ObjectEnum : OpenStringEnum<ObjectEnum>
{
    private ObjectEnum(string value) : base(value)
    {
    }

    public static readonly ObjectEnum Project = new("PROJECT");

    public static readonly ObjectEnum Portfolio = new("PORTFOLIO");

    public static readonly ObjectEnum Program = new("PROGRAM");

    public static readonly ObjectEnum Company = new("COMPANY");

    public static readonly ObjectEnum Group = new("GROUP");

    public static readonly ObjectEnum Template = new("TEMPLATE");

    public static readonly ObjectEnum Asset = new("ASSET");

    public static readonly ObjectEnum Brand = new("BRAND");

    public static readonly ObjectEnum OriginalRequest = new("ORIGINAL_REQUEST");

    public TResult Match<TResult>(Func<TResult> onProject,
        Func<TResult> onPortfolio,
        Func<TResult> onProgram,
        Func<TResult> onCompany,
        Func<TResult> onGroup,
        Func<TResult> onTemplate,
        Func<TResult> onAsset,
        Func<TResult> onBrand,
        Func<TResult> onOriginalRequest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Project => onProject(),
            _ when this == Portfolio => onPortfolio(),
            _ when this == Program => onProgram(),
            _ when this == Company => onCompany(),
            _ when this == Group => onGroup(),
            _ when this == Template => onTemplate(),
            _ when this == Asset => onAsset(),
            _ when this == Brand => onBrand(),
            _ when this == OriginalRequest => onOriginalRequest(),
            _ => otherwise(Value)
        };

    public void Match(Action onProject,
        Action onPortfolio,
        Action onProgram,
        Action onCompany,
        Action onGroup,
        Action onTemplate,
        Action onAsset,
        Action onBrand,
        Action onOriginalRequest,
        Action<string> otherwise)
    {
        if (this == Project) onProject();
        else if (this == Portfolio) onPortfolio();
        else if (this == Program) onProgram();
        else if (this == Company) onCompany();
        else if (this == Group) onGroup();
        else if (this == Template) onTemplate();
        else if (this == Asset) onAsset();
        else if (this == Brand) onBrand();
        else if (this == OriginalRequest) onOriginalRequest();
        else otherwise(Value);
    }
}
