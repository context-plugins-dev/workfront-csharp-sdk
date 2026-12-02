using System.Collections.Generic;
using Workfront.Models;

namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the SearchRecordsPost operation.
/// </summary>
public sealed record SearchRecordsPostRequest
{
    /// <summary>
    /// Alias of the record type
    /// </summary>
    public string? RecordTypeAlias { get; init; }

    /// <summary>
    /// Flag to include alias support
    /// </summary>
    public bool? Aliased { get; init; }

    /// <summary>
    /// List of attributes to be included in the response
    /// </summary>
    public IReadOnlyList<string>? Attributes { get; init; }

    public required RecordSearchDto Body { get; init; }
}
