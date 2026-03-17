namespace CustomsLens;

/// <summary>
/// A shipping address with enough detail to determine customs territory.
/// </summary>
public record ShippingAddress
{
    /// <summary>ISO 3166-1 alpha-2 country code (e.g. "US", "GB").</summary>
    public required string CountryCode { get; init; }

    /// <summary>State, province, or region code (e.g. "GU", "NIR", "CN").</summary>
    public string? StateCode { get; init; }

    /// <summary>ZIP or postal code (e.g. "96910", "BT1 1AA").</summary>
    public string? PostalCode { get; init; }
}
