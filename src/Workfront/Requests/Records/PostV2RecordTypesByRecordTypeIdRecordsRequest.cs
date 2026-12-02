using Workfront.Models;

namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the PostV2RecordTypesByRecordTypeIdRecords operation.
/// </summary>
public sealed record PostV2RecordTypesByRecordTypeIdRecordsRequest
{
    /// <summary>
    /// ID of the record type
    /// </summary>
    public required string RecordTypeId { get; init; }

    public required RecordBaseDto Body { get; init; }
}
