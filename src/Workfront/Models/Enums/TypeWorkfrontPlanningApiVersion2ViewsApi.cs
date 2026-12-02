using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

/// <summary>
/// Type of the view (TABLE, TIMELINE, CALENDAR, LIST, GALLERY)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeWorkfrontPlanningApiVersion2ViewsApi>))]
public sealed record TypeWorkfrontPlanningApiVersion2ViewsApi : OpenStringEnum<TypeWorkfrontPlanningApiVersion2ViewsApi>
{
    private TypeWorkfrontPlanningApiVersion2ViewsApi(string value) : base(value)
    {
    }

    public static readonly TypeWorkfrontPlanningApiVersion2ViewsApi Table = new("table");

    public static readonly TypeWorkfrontPlanningApiVersion2ViewsApi Timeline = new("timeline");

    public static readonly TypeWorkfrontPlanningApiVersion2ViewsApi Calendar = new("calendar");

    public static readonly TypeWorkfrontPlanningApiVersion2ViewsApi List = new("list");

    public static readonly TypeWorkfrontPlanningApiVersion2ViewsApi Gallery = new("gallery");

    public TResult Match<TResult>(Func<TResult> onTable,
        Func<TResult> onTimeline,
        Func<TResult> onCalendar,
        Func<TResult> onList,
        Func<TResult> onGallery,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Table => onTable(),
            _ when this == Timeline => onTimeline(),
            _ when this == Calendar => onCalendar(),
            _ when this == List => onList(),
            _ when this == Gallery => onGallery(),
            _ => otherwise(Value)
        };

    public void Match(Action onTable,
        Action onTimeline,
        Action onCalendar,
        Action onList,
        Action onGallery,
        Action<string> otherwise)
    {
        if (this == Table) onTable();
        else if (this == Timeline) onTimeline();
        else if (this == Calendar) onCalendar();
        else if (this == List) onList();
        else if (this == Gallery) onGallery();
        else otherwise(Value);
    }
}
