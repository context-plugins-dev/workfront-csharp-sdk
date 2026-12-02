using Workfront.Core.Models;

namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the UploadThumbnail operation.
/// </summary>
public sealed record UploadThumbnailRequest
{
    /// <summary>
    /// ID of the record
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// PNG or JPEG image file
    /// </summary>
    public required BinaryContent File { get; init; }
}
