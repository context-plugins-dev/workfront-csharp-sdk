using System.Collections.Generic;
using Workfront.Core.Validation.Attributes;

namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the GetRecordsByRecordType operation.
/// </summary>
public sealed record GetRecordsByRecordTypeRequest
{
    /// <summary>
    /// ID of the record type
    /// </summary>
    public required string RecordTypeId { get; init; }

    /// <summary>
    /// Zero-based page index (0..N)
    /// </summary>
    [Minimum(0)]
    public int Page { get; init; } = 0;

    /// <summary>
    /// The size of the page to be returned
    /// </summary>
    [Minimum(1)]
    public int Size { get; init; } = 20;

    /// <summary>
    /// Sorting criteria in the format: property,(asc|desc). Default sort order is ascending. Multiple sort criteria are supported.
    /// </summary>
    public IReadOnlyList<string>? Sort { get; init; }
}
