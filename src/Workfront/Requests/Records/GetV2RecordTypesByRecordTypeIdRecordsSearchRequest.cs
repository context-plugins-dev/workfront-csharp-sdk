using System.Collections.Generic;
using Workfront.Core.Validation.Attributes;

namespace Workfront.Requests.Records;

/// <summary>
/// The inputs of the GetV2RecordTypesByRecordTypeIdRecordsSearch operation.
/// </summary>
public sealed record GetV2RecordTypesByRecordTypeIdRecordsSearchRequest
{
    /// <summary>
    /// ID of the record type
    /// </summary>
    public required string RecordTypeId { get; init; }

    /// <summary>
    /// Alias of the record type
    /// </summary>
    public string? RecordTypeAlias { get; init; }

    /// <summary>
    /// Flag to include alias support in response (field keys will be aliases instead of IDs)
    /// </summary>
    public bool Aliased { get; init; } = false;

    /// <summary>
    /// JSON filter using the composite filter pattern. Example: {"operator":"AND","conditions":[{"fieldId":"status","condition":"IS","value":"Active"}]}
    /// </summary>
    public string? Filter { get; init; }

    /// <summary>
    /// List of field IDs to group results by
    /// </summary>
    public IReadOnlyList<string>? GroupingFieldIds { get; init; }

    /// <summary>
    /// List of workspace IDs to scope the search to (for global record types)
    /// </summary>
    public IReadOnlyList<string>? ScopeWorkspaceIds { get; init; }

    /// <summary>
    /// ID of the global record type workspace field (for global record types)
    /// </summary>
    public string? GlobalRecordTypeWorkspaceFieldId { get; init; }

    /// <summary>
    /// List of field IDs to include in the record's data
    /// </summary>
    public IReadOnlyList<string>? FieldIds { get; init; }

    /// <summary>
    /// List of field aliases to include in the record's data
    /// </summary>
    public IReadOnlyList<string>? FieldAliases { get; init; }

    /// <summary>
    /// Zero-based page index (0..N)
    /// </summary>
    [Minimum(0)]
    public int Page { get; init; } = 0;

    /// <summary>
    /// The size of the page to be returned
    /// </summary>
    [Minimum(1)]
    public int Size { get; init; } = 100;

    /// <summary>
    /// Sorting criteria in the format: property,(asc|desc). Default sort order is ascending. Multiple sort criteria are supported.
    /// </summary>
    public IReadOnlyList<string>? Sort { get; init; }
}
