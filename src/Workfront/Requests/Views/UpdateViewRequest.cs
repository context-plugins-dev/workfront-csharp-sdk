using Workfront.Models;

namespace Workfront.Requests.Views;

/// <summary>
/// The inputs of the UpdateView operation.
/// </summary>
public sealed record UpdateViewRequest
{
    /// <summary>
    /// ID of the view to be updated
    /// </summary>
    public required string Id { get; init; }

    public required ViewDto Body { get; init; }
}
