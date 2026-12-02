using Workfront.Models;

namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the MoveRecords operation.
/// </summary>
public sealed record MoveRecordsRequest
{
    /// <summary>
    /// ID of the record type
    /// </summary>
    public required string RecordTypeId { get; init; }

    public required MoveRecordsRequestDto Body { get; init; }
}
