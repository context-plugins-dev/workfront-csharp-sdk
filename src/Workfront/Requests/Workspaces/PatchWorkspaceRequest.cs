using Workfront.Models;

namespace Workfront.Requests.Workspaces;

/// <summary>
/// The inputs of the PatchWorkspace operation.
/// </summary>
public sealed record PatchWorkspaceRequest
{
    /// <summary>
    /// ID of the workspace to be patched
    /// </summary>
    public required string Id { get; init; }

    public required WorkspaceBaseDto Body { get; init; }
}
