using System.Collections.Generic;

namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the SearchRecordsGet operation.
/// </summary>
public sealed record SearchRecordsGetRequest
{
    /// <summary>
    /// Id of the record type
    /// </summary>
    public string? RecordTypeId { get; init; }

    /// <summary>
    /// Alias of the record type
    /// </summary>
    public string? RecordTypeAlias { get; init; }

    /// <summary>
    /// Flag to include alias support
    /// </summary>
    public bool? Aliased { get; init; }

    /// <summary>
    /// Filters
    /// </summary>
    public string? Filters { get; init; }

    /// <summary>
    /// Grouping field ids
    /// </summary>
    public IReadOnlyList<string>? GroupingFieldIds { get; init; }

    /// <summary>
    /// Offset
    /// </summary>
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Limit
    /// </summary>
    public int Limit { get; init; } = 500;

    /// <summary>
    /// Row order view id
    /// </summary>
    public string? RowOrderViewId { get; init; }

    /// <summary>
    /// List of attributes to be included in the response
    /// </summary>
    public IReadOnlyList<string>? Attributes { get; init; }
}
