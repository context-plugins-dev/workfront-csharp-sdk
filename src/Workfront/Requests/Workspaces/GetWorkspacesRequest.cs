using System.Collections.Generic;

namespace Workfront.Requests.Workspaces;

/// <summary>
/// The inputs of the GetWorkspaces operation.
/// </summary>
public sealed record GetWorkspacesRequest
{
    /// <summary>
    /// List of attributes to be included in the response
    /// </summary>
    public IReadOnlyList<string>? Attributes { get; init; }
}
