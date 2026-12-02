using Workfront.Models;

namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the CreateRecord operation.
/// </summary>
public sealed record CreateRecordRequest
{
    public required RecordDto Body { get; init; }
}
