using System;
using System.Text.Json.Serialization;
using Workfront.Core.Enum;

namespace Workfront.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AggregationFunction>))]
public sealed record AggregationFunction : OpenStringEnum<AggregationFunction>
{
    private AggregationFunction(string value) : base(value)
    {
    }

    public static readonly AggregationFunction Sum = new("SUM");

    public static readonly AggregationFunction Avg = new("AVG");

    public static readonly AggregationFunction Min = new("MIN");

    public static readonly AggregationFunction Max = new("MAX");

    public TResult Match<TResult>(Func<TResult> onSum,
        Func<TResult> onAvg,
        Func<TResult> onMin,
        Func<TResult> onMax,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sum => onSum(),
            _ when this == Avg => onAvg(),
            _ when this == Min => onMin(),
            _ when this == Max => onMax(),
            _ => otherwise(Value)
        };

    public void Match(Action onSum, Action onAvg, Action onMin, Action onMax, Action<string> otherwise)
    {
        if (this == Sum) onSum();
        else if (this == Avg) onAvg();
        else if (this == Min) onMin();
        else if (this == Max) onMax();
        else otherwise(Value);
    }
}
