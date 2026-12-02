namespace Workfront.Requests.RecordTypes;

/// <summary>
/// The inputs of the DetachRecordTypeFromWorkspace operation.
/// </summary>
public sealed record DetachRecordTypeFromWorkspaceRequest
{
    /// <summary>
    /// ID of the workspace
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// ID of the record type to detach
    /// </summary>
    public required string RecordTypeId { get; init; }
}
