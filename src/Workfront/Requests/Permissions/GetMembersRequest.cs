namespace Workfront.Requests.Permissions;

/// <summary>
/// The inputs of the GetMembers operation.
/// </summary>
public sealed record GetMembersRequest
{
    /// <summary>
    /// Type of resource (workspaces, record-types, records, views)
    /// </summary>
    public required string ResourceType { get; init; }

    /// <summary>
    /// ID of the resource
    /// </summary>
    public required string ResourceId { get; init; }
}
