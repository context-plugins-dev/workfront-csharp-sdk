namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the DeleteV2RecordsById operation.
/// </summary>
public sealed record DeleteV2RecordsByIdRequest
{
    /// <summary>
    /// ID of the record to be deleted
    /// </summary>
    public required string Id { get; init; }
}
