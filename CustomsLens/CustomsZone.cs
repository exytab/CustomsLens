namespace CustomsLens;

/// <summary>
/// Represents a customs zone within a country that forms a separate customs territory.
/// </summary>
public record CustomsZone
{
    public string Id { get; }
    public string Name { get; }
    public HashSet<string> StateCodes { get; }
    public List<string> PostalPrefixes { get; }
    public string Notes { get; }

    public CustomsZone(string id, string name, string[] stateCodes, string[] postalPrefixes, string notes)
    {
        Id = id;
        Name = name;
        StateCodes = new HashSet<string>(stateCodes, StringComparer.OrdinalIgnoreCase);
        PostalPrefixes = new List<string>(postalPrefixes);
        Notes = notes;
    }
}
