using Workfront.Models;

namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the UpdateRecord operation.
/// </summary>
public sealed record UpdateRecordRequest
{
    /// <summary>
    /// ID of the record to be updated
    /// </summary>
    public required string Id { get; init; }

    public required RecordDto Body { get; init; }
}
