using Workfront.Core.Validation.Attributes;
using Workfront.Models;

namespace Workfront.Requests.RecordTypes;

/// <summary>
/// The inputs of the CreateRecordType operation.
/// </summary>
public sealed record CreateRecordTypeRequest
{
    /// <summary>
    /// ID of the workspace
    /// </summary>
    public required string WorkspaceId { get; init; }

    /// <summary>
    /// Zero-based index of the section to add the record type to. Defaults to 0 (first section).
    /// </summary>
    [Minimum(0)]
    public int SectionIndex { get; init; } = 0;

    public required RecordTypeBaseDto Body { get; init; }
}
