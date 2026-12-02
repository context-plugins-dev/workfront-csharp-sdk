using Workfront.Core.Validation.Attributes;

namespace Workfront.Requests.Workspaces;

/// <summary>
/// The inputs of the GetV2Workspaces operation.
/// </summary>
public sealed record GetV2WorkspacesRequest
{
    /// <summary>
    /// Cursor from the previous page response for fetching the next page
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of items to return per page (1-50, default 20)
    /// </summary>
    [Minimum(1)]
    [Maximum(50)]
    public int Limit { get; init; } = 20;
}
