namespace Workfront.Requests.Fields;

/// <summary>
/// The inputs of the GetField operation.
/// </summary>
public sealed record GetFieldRequest
{
    /// <summary>
    /// ID of the field to be retrieved
    /// </summary>
    public required string Id { get; init; }
}
