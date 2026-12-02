using Workfront.Models;

namespace Workfront.Requests.Fields;

/// <summary>
/// The inputs of the PatchField operation.
/// </summary>
public sealed record PatchFieldRequest
{
    /// <summary>
    /// ID of the field to be patched
    /// </summary>
    public required string Id { get; init; }

    public required FieldDto Body { get; init; }
}
