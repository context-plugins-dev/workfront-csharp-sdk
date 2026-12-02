using Workfront.Models;

namespace Workfront.Requests.Workspaces;

/// <summary>
/// The inputs of the UpdateWorkspace operation.
/// </summary>
public sealed record UpdateWorkspaceRequest
{
    /// <summary>
    /// ID of the workspace to be updated
    /// </summary>
    public required string Id { get; init; }

    public required WorkspaceBaseDto Body { get; init; }
}
