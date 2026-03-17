namespace CustomsLens;

/// <summary>
/// Determines whether a shipment between two addresses within the same sovereign state
/// requires customs clearance due to separate customs territories.
/// </summary>
public static partial class CustomsTerritoryResolver
{
    /// <summary>
    /// Check if a shipment between two addresses requires customs clearance.
    /// Covers both international (different country codes) and intra-country cases
    /// (same country code but different customs territories).
    /// </summary>
    public static CustomsResult Evaluate(ShippingAddress from, ShippingAddress to)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);

        var fromCountry = Normalize(from.CountryCode);
        var toCountry = Normalize(to.CountryCode);

        // Different country codes → always customs (trivial case)
        if (fromCountry != toCountry)
        {
            return new CustomsResult
            {
                RequiresCustoms = true,
                Reason = CustomsReason.InternationalShipment,
                Description = $"International shipment: {fromCountry} → {toCountry}."
            };
        }

        // Same country code → check for intra-country customs zones
        var fromZone = ResolveZone(fromCountry, from.StateCode, from.PostalCode);
        var toZone = ResolveZone(toCountry, to.StateCode, to.PostalCode);

        // Both in mainland (no special zone detected)
        if (fromZone is null && toZone is null)
        {
            return new CustomsResult
            {
                RequiresCustoms = false,
                Reason = CustomsReason.DomesticShipment,
                Description = $"Domestic shipment within {fromCountry}. No customs required."
            };
        }

        // Both in the SAME special zone → domestic within that zone
        if (fromZone is not null && toZone is not null && fromZone.Id == toZone.Id)
        {
            return new CustomsResult
            {
                RequiresCustoms = false,
                Reason = CustomsReason.SameCustomsZone,
                Description = $"Both addresses are within {fromZone.Name}. No customs required."
            };
        }

        // One is in a special zone, the other is mainland or different zone
        var zone = fromZone ?? toZone;
        return new CustomsResult
        {
            RequiresCustoms = true,
            Reason = CustomsReason.IntraCountryCustomsTerritory,
            FromZone = fromZone,
            ToZone = toZone,
            Description = $"Intra-country customs required: {fromZone?.Name ?? $"{fromCountry} mainland"} → {toZone?.Name ?? $"{toCountry} mainland"}. {zone?.Notes}"
        };
    }

    /// <summary>
    /// Returns all known customs zones for a given country code.
    /// Useful for UI: show a warning when user selects an address in one of these zones.
    /// </summary>
    public static IReadOnlyList<CustomsZone> GetCustomsZones(string countryCode)
    {
        var code = Normalize(countryCode);
        return Zones.TryGetValue(code, out var zones)
            ? zones.AsReadOnly()
            : Array.Empty<CustomsZone>();
    }

    /// <summary>
    /// Returns all countries that have intra-country customs territories.
    /// </summary>
    public static IReadOnlyList<string> GetCountriesWithIntraCustoms()
        => Zones.Keys.ToList().AsReadOnly();

    // ──────────────────────────────────────────────
    // Internal resolution
    // ──────────────────────────────────────────────

    private static CustomsZone? ResolveZone(string countryCode, string? stateCode, string? postalCode)
    {
        if (!Zones.TryGetValue(countryCode, out var zones))
            return null;

        var normalizedState = stateCode?.Trim().ToUpperInvariant();
        var normalizedPostal = postalCode?.Trim().ToUpperInvariant().Replace(" ", "");

        foreach (var zone in zones)
        {
            // Match by state/province code
            if (normalizedState is not null && zone.StateCodes.Contains(normalizedState))
                return zone;

            // Match by postal/ZIP prefix
            if (normalizedPostal is not null && zone.PostalPrefixes.Any(p => normalizedPostal.StartsWith(p, StringComparison.Ordinal)))
                return zone;
        }

        return null;
    }

    private static string Normalize(string code)
        => code?.Trim().ToUpperInvariant()
           ?? throw new ArgumentException("Country code cannot be null.");
}
