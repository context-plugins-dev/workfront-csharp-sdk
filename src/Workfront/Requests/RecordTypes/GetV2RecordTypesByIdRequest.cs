namespace Workfront.Requests.RecordTypes;

/// <summary>
/// The inputs of the GetV2RecordTypesById operation.
/// </summary>
public sealed record GetV2RecordTypesByIdRequest
{
    /// <summary>
    /// ID of the record type to be retrieved
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// ID of the workspace to scope dynamic field resolution for global/dynamic record types
    /// </summary>
    public string? ScopeWorkspaceId { get; init; }
}
