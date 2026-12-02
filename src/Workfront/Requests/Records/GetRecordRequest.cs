using System.Collections.Generic;

namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the GetRecord operation.
/// </summary>
public sealed record GetRecordRequest
{
    /// <summary>
    /// ID of the record to be retrieved
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Flag to include alias support
    /// </summary>
    public bool? Aliased { get; init; }

    /// <summary>
    /// List of attributes to be included in the response
    /// </summary>
    public IReadOnlyList<string>? Attributes { get; init; }
}
