using System.Collections.Generic;

namespace Workfront.Requests.RecordTypes;

/// <summary>
/// The inputs of the GetRecordTypes operation.
/// </summary>
public sealed record GetRecordTypesRequest
{
    /// <summary>
    /// ID of the workspace
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// List of attributes to be included in the response
    /// </summary>
    public IReadOnlyList<string>? Attributes { get; init; }
}
