namespace Workfront.Requests.Fields;

/// <summary>
/// The inputs of the DeleteField operation.
/// </summary>
public sealed record DeleteFieldRequest
{
    /// <summary>
    /// ID of the field to be deleted
    /// </summary>
    public required string Id { get; init; }
}
