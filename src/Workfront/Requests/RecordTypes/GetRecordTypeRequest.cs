using System.Collections.Generic;

namespace Workfront.Requests.RecordTypes;

/// <summary>
/// The inputs of the GetRecordType operation.
/// </summary>
public sealed record GetRecordTypeRequest
{
    /// <summary>
    /// ID of the record type to be retrieved
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// List of attributes to be included in the response
    /// </summary>
    public IReadOnlyList<string>? Attributes { get; init; }
}
