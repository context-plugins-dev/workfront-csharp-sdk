using Workfront.Models;

namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the PatchRecord operation.
/// </summary>
public sealed record PatchRecordRequest
{
    /// <summary>
    /// ID of the record to be patched
    /// </summary>
    public required string Id { get; init; }

    public required RecordBaseDto Body { get; init; }
}
