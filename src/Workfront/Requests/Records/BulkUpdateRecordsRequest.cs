using System.Collections.Generic;
using Workfront.Models;

namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the BulkUpdateRecords operation.
/// </summary>
public sealed record BulkUpdateRecordsRequest
{
    /// <summary>
    /// ID of the record type
    /// </summary>
    public required string RecordTypeId { get; init; }

    /// <summary>
    /// Flag to include alias support in response (field keys will be aliases instead of IDs)
    /// </summary>
    public bool Aliased { get; init; } = false;

    public required IReadOnlyList<RecordBaseDto> Body { get; init; }
}
