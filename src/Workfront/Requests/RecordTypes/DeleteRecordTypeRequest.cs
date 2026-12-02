namespace Workfront.Requests.RecordTypes;

/// <summary>
/// The inputs of the DeleteRecordType operation.
/// </summary>
public sealed record DeleteRecordTypeRequest
{
    /// <summary>
    /// ID of the record type to be deleted
    /// </summary>
    public required string Id { get; init; }
}
