using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VisualizationTypeFieldNumberOptions>))]
public sealed class VisualizationTypeFieldNumberOptions : OpenStringEnum<VisualizationTypeFieldNumberOptions>
{
    private VisualizationTypeFieldNumberOptions(string value) : base(value)
    {
    }

    public static readonly VisualizationTypeFieldNumberOptions Text = new("TEXT");

    public static readonly VisualizationTypeFieldNumberOptions ProgressBar = new("PROGRESS_BAR");

    public static readonly VisualizationTypeFieldNumberOptions ProgressCircle = new("PROGRESS_CIRCLE");

    public TResult Match<TResult>(Func<TResult> onText,
        Func<TResult> onProgressBar,
        Func<TResult> onProgressCircle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == ProgressBar => onProgressBar(),
            _ when this == ProgressCircle => onProgressCircle(),
            _ => otherwise(Value)
        };

    public void Match(Action onText, Action onProgressBar, Action onProgressCircle, Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == ProgressBar) onProgressBar();
        else if (this == ProgressCircle) onProgressCircle();
        else otherwise(Value);
    }
}
