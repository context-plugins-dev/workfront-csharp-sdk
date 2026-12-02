using System.Collections.Generic;

namespace Workfront.Requests.Workspaces;

/// <summary>
/// The inputs of the GetWorkspace operation.
/// </summary>
public sealed record GetWorkspaceRequest
{
    /// <summary>
    /// ID of the workspace to be retrieved
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// List of attributes to be included in the response
    /// </summary>
    public IReadOnlyList<string>? Attributes { get; init; }
}
