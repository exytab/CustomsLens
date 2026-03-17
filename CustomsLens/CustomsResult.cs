namespace CustomsLens;

/// <summary>
/// Result of customs territory evaluation.
/// </summary>
public record CustomsResult
{
    public required bool RequiresCustoms { get; init; }
    public required CustomsReason Reason { get; init; }
    public required string Description { get; init; }
    public CustomsZone? FromZone { get; init; }
    public CustomsZone? ToZone { get; init; }
}
