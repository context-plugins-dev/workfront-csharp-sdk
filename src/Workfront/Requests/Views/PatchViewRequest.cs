using Workfront.Models;

namespace Workfront.Requests.Views;

/// <summary>
/// The inputs of the PatchView operation.
/// </summary>
public sealed record PatchViewRequest
{
    /// <summary>
    /// ID of the view to be patched
    /// </summary>
    public required string Id { get; init; }

    public required ViewDto Body { get; init; }
}
