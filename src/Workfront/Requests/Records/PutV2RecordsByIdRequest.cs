using Workfront.Models;

namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the PutV2RecordsById operation.
/// </summary>
public sealed record PutV2RecordsByIdRequest
{
    /// <summary>
    /// ID of the record to be updated
    /// </summary>
    public required string Id { get; init; }

    public required RecordBaseDto Body { get; init; }
}
