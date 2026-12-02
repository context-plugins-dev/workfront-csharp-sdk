using Workfront.Models;

namespace Workfront.Requests.RecordTypes;

/// <summary>
/// The inputs of the PatchRecordType operation.
/// </summary>
public sealed record PatchRecordTypeRequest
{
    /// <summary>
    /// ID of the record type to be patched
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// For global record types, the workspace whose default-permission rule is set when permissionSettings is provided. Defaults to the primary workspace; ignored for regular record types.
    /// </summary>
    public string? ScopeWorkspaceId { get; init; }

    public required RecordTypeDto2 Body { get; init; }
}
