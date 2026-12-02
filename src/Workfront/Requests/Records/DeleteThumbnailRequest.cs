namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the DeleteThumbnail operation.
/// </summary>
public sealed record DeleteThumbnailRequest
{
    /// <summary>
    /// ID of the record
    /// </summary>
    public required string Id { get; init; }
}
