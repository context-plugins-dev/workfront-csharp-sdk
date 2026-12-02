using Workfront.Models;

namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the BulkDeleteRecords operation.
/// </summary>
public sealed record BulkDeleteRecordsRequest
{
    /// <summary>
    /// ID of the record type
    /// </summary>
    public required string RecordTypeId { get; init; }

    public required BulkDeleteRequestDto Body { get; init; }
}
