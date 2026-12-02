namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the DeleteRecord operation.
/// </summary>
public sealed record DeleteRecordRequest
{
    /// <summary>
    /// ID of the record to be deleted
    /// </summary>
    public required string Id { get; init; }
}
