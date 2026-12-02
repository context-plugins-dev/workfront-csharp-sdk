namespace Workfront.Requests.Workspaces;

/// <summary>
/// The inputs of the GetV2WorkspacesById operation.
/// </summary>
public sealed record GetV2WorkspacesByIdRequest
{
    /// <summary>
    /// ID of the workspace to be retrieved
    /// </summary>
    public required string Id { get; init; }
}
