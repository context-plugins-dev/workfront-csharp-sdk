using Workfront.Models;

namespace Workfront.Requests.Fields;

/// <summary>
/// The inputs of the UpdateField operation.
/// </summary>
public sealed record UpdateFieldRequest
{
    /// <summary>
    /// ID of the field to be updated
    /// </summary>
    public required string Id { get; init; }

    public required FieldDto Body { get; init; }
}
