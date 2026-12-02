using Workfront.Models;

namespace Workfront.Requests.Fields;

/// <summary>
/// The inputs of the CreateField operation.
/// </summary>
public sealed record CreateFieldRequest
{
    /// <summary>
    /// ID of the record type
    /// </summary>
    public required string RecordTypeId { get; init; }

    public required FieldDto Body { get; init; }
}
