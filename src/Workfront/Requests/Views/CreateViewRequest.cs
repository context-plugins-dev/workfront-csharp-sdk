using Workfront.Models;

namespace Workfront.Requests.Views;

/// <summary>
/// The inputs of the CreateView operation.
/// </summary>
public sealed record CreateViewRequest
{
    /// <summary>
    /// ID of the record type
    /// </summary>
    public required string RecordTypeId { get; init; }

    public required ViewDto Body { get; init; }
}
