namespace Workfront.Requests.Workspaces;

/// <summary>
/// The inputs of the DeleteWorkspace operation.
/// </summary>
public sealed record DeleteWorkspaceRequest
{
    /// <summary>
    /// ID of the workspace to be deleted
    /// </summary>
    public required string Id { get; init; }
}
