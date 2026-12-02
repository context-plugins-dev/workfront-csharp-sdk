using Workfront.Models;

namespace Workfront.Requests.Workspaces;

/// <summary>
/// The inputs of the CreateWorkspace operation.
/// </summary>
public sealed record CreateWorkspaceRequest
{
    public required WorkspaceBaseDto Body { get; init; }
}
