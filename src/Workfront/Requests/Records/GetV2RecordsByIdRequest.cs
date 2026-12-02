namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the GetV2RecordsById operation.
/// </summary>
public sealed record GetV2RecordsByIdRequest
{
    /// <summary>
    /// ID of the record to be retrieved
    /// </summary>
    public required string Id { get; init; }
}
