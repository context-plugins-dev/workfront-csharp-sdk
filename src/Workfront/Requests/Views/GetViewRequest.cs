namespace Workfront.Requests.Views;

/// <summary>
/// The inputs of the GetView operation.
/// </summary>
public sealed record GetViewRequest
{
    /// <summary>
    /// ID of the view to be retrieved
    /// </summary>
    public required string Id { get; init; }
}
