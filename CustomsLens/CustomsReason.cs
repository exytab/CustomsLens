namespace CustomsLens;

public enum CustomsReason
{
    /// <summary>Different country codes → always customs.</summary>
    InternationalShipment,

    /// <summary>Same country, same customs zone (or both mainland) → no customs.</summary>
    DomesticShipment,

    /// <summary>Both addresses are within the same special customs zone.</summary>
    SameCustomsZone,

    /// <summary>Same country code but different customs territories.</summary>
    IntraCountryCustomsTerritory,
}
