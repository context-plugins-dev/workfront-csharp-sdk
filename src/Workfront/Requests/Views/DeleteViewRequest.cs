namespace Workfront.Requests.Views;

/// <summary>
/// The inputs of the DeleteView operation.
/// </summary>
public sealed record DeleteViewRequest
{
    /// <summary>
    /// ID of the view to be deleted
    /// </summary>
    public required string Id { get; init; }
}
