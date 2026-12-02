using Workfront.Core.Validation.Attributes;

namespace Workfront.Requests.Fields;

/// <summary>
/// The inputs of the GetFieldsByRecordType operation.
/// </summary>
public sealed record GetFieldsByRecordTypeRequest
{
    /// <summary>
    /// ID of the record type
    /// </summary>
    public required string RecordTypeId { get; init; }

    /// <summary>
    /// Cursor from the previous page response for fetching the next page
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of items to return per page (1-100, default 20)
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;
}
