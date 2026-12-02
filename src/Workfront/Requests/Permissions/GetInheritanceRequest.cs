namespace Workfront.Requests.Permissions;

/// <summary>
/// The inputs of the GetInheritance operation.
/// </summary>
public sealed record GetInheritanceRequest
{
    /// <summary>
    /// Type of resource (must be record-types)
    /// </summary>
    public required string ResourceType { get; init; }

    /// <summary>
    /// ID of the resource
    /// </summary>
    public required string ResourceId { get; init; }
}
