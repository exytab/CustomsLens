using CustomsLens;

namespace CustomsLensTests;

public class CustomsTerritoryResolverTests
{
    // ─── International (trivial) ────────────────────────────

    [Test]
    public async Task DifferentCountries_ReturnsInternational()
    {
        var from = new ShippingAddress { CountryCode = "US", StateCode = "CA" };
        var to = new ShippingAddress { CountryCode = "DE", PostalCode = "10115" };

        var result = CustomsTerritoryResolver.Evaluate(from, to);

        await Assert.That(result.RequiresCustoms).IsTrue();
        await Assert.That(result.Reason).IsEqualTo(CustomsReason.InternationalShipment);
    }

    // ─── Domestic (no customs) ──────────────────────────────

    [Test]
    public async Task SameCountry_BothMainland_NoCustsoms()
    {
        var from = new ShippingAddress { CountryCode = "US", StateCode = "NY", PostalCode = "10001" };
        var to = new ShippingAddress { CountryCode = "US", StateCode = "CA", PostalCode = "90210" };

        var result = CustomsTerritoryResolver.Evaluate(from, to);

        await Assert.That(result.RequiresCustoms).IsFalse();
        await Assert.That(result.Reason).IsEqualTo(CustomsReason.DomesticShipment);
    }

    [Test]
    public async Task SameCountry_BothInSameZone_NoCustoms()
    {
        var from = new ShippingAddress { CountryCode = "US", StateCode = "GU", PostalCode = "96910" };
        var to = new ShippingAddress { CountryCode = "US", StateCode = "GU", PostalCode = "96929" };

        var result = CustomsTerritoryResolver.Evaluate(from, to);

        await Assert.That(result.RequiresCustoms).IsFalse();
        await Assert.That(result.Reason).IsEqualTo(CustomsReason.SameCustomsZone);
    }

    // ─── US intra-country ───────────────────────────────────

    [Test]
    [Arguments("GU", "96910")]
    [Arguments("AS", "96799")]
    [Arguments("VI", "00802")]
    [Arguments("MP", "96950")]
    public async Task US_MainlandToTerritory_RequiresCustoms(string toState, string toZip)
    {
        var from = new ShippingAddress { CountryCode = "US", StateCode = "NY", PostalCode = "10001" };
        var to = new ShippingAddress { CountryCode = "US", StateCode = toState, PostalCode = toZip };

        var result = CustomsTerritoryResolver.Evaluate(from, to);

        await Assert.That(result.RequiresCustoms).IsTrue();
        await Assert.That(result.Reason).IsEqualTo(CustomsReason.IntraCountryCustomsTerritory);
    }

    [Test]
    public async Task US_Guam_MatchByStateCode_WithoutZip()
    {
        var from = new ShippingAddress { CountryCode = "US", StateCode = "TX" };
        var to = new ShippingAddress { CountryCode = "US", StateCode = "GU" };

        var result = CustomsTerritoryResolver.Evaluate(from, to);

        await Assert.That(result.RequiresCustoms).IsTrue();
        await Assert.That(result.Reason).IsEqualTo(CustomsReason.IntraCountryCustomsTerritory);
    }

    // ─── GB / Northern Ireland ──────────────────────────────

    [Test]
    public async Task GB_MainlandToNorthernIreland_ByPostalPrefix()
    {
        var from = new ShippingAddress { CountryCode = "GB", PostalCode = "SW1A 1AA" };
        var to = new ShippingAddress { CountryCode = "GB", PostalCode = "BT1 5GS" };

        var result = CustomsTerritoryResolver.Evaluate(from, to);

        await Assert.That(result.RequiresCustoms).IsTrue();
        await Assert.That(result.Reason).IsEqualTo(CustomsReason.IntraCountryCustomsTerritory);
        await Assert.That(result.ToZone).IsNotNull();
        await Assert.That(result.ToZone!.Id).IsEqualTo("GB-NIR");
    }

    [Test]
    public async Task GB_MainlandToMainland_NoCustoms()
    {
        var from = new ShippingAddress { CountryCode = "GB", PostalCode = "SW1A 1AA" };
        var to = new ShippingAddress { CountryCode = "GB", PostalCode = "M1 1AA" };

        var result = CustomsTerritoryResolver.Evaluate(from, to);

        await Assert.That(result.RequiresCustoms).IsFalse();
    }

    // ─── Spain ──────────────────────────────────────────────

    [Test]
    [Arguments("35001")] // Las Palmas (Canary Islands)
    [Arguments("38001")] // Santa Cruz de Tenerife (Canary Islands)
    [Arguments("51001")] // Ceuta
    [Arguments("52001")] // Melilla
    public async Task ES_MainlandToSpecialTerritory_RequiresCustoms(string toZip)
    {
        var from = new ShippingAddress { CountryCode = "ES", PostalCode = "28001" }; // Madrid
        var to = new ShippingAddress { CountryCode = "ES", PostalCode = toZip };

        var result = CustomsTerritoryResolver.Evaluate(from, to);

        await Assert.That(result.RequiresCustoms).IsTrue();
        await Assert.That(result.Reason).IsEqualTo(CustomsReason.IntraCountryCustomsTerritory);
    }

    // ─── Italy ──────────────────────────────────────────────

    [Test]
    public async Task IT_MainlandToLivigno_RequiresCustoms()
    {
        var from = new ShippingAddress { CountryCode = "IT", PostalCode = "20121" }; // Milan
        var to = new ShippingAddress { CountryCode = "IT", PostalCode = "23030" };   // Livigno

        var result = CustomsTerritoryResolver.Evaluate(from, to);

        await Assert.That(result.RequiresCustoms).IsTrue();
    }

    // ─── Germany ────────────────────────────────────────────

    [Test]
    [Arguments("27498")] // Heligoland
    [Arguments("78266")] // Büsingen
    public async Task DE_MainlandToExclave_RequiresCustoms(string toZip)
    {
        var from = new ShippingAddress { CountryCode = "DE", PostalCode = "10115" }; // Berlin
        var to = new ShippingAddress { CountryCode = "DE", PostalCode = toZip };

        var result = CustomsTerritoryResolver.Evaluate(from, to);

        await Assert.That(result.RequiresCustoms).IsTrue();
    }

    // ─── Norway / Svalbard ──────────────────────────────────

    [Test]
    public async Task NO_MainlandToSvalbard_RequiresCustoms()
    {
        var from = new ShippingAddress { CountryCode = "NO", PostalCode = "0101" }; // Oslo
        var to = new ShippingAddress { CountryCode = "NO", PostalCode = "9170" };   // Longyearbyen

        var result = CustomsTerritoryResolver.Evaluate(from, to);

        await Assert.That(result.RequiresCustoms).IsTrue();
    }

    // ─── Case insensitivity ─────────────────────────────────

    [Test]
    public async Task CountryCode_IsCaseInsensitive()
    {
        var from = new ShippingAddress { CountryCode = "us", StateCode = "ny" };
        var to = new ShippingAddress { CountryCode = "US", StateCode = "GU" };

        var result = CustomsTerritoryResolver.Evaluate(from, to);

        await Assert.That(result.RequiresCustoms).IsTrue();
    }

    [Test]
    public async Task PostalCode_WithSpaces_StillMatches()
    {
        var from = new ShippingAddress { CountryCode = "GB", PostalCode = "SW1A 1AA" };
        var to = new ShippingAddress { CountryCode = "GB", PostalCode = "BT 1 5GS" };

        var result = CustomsTerritoryResolver.Evaluate(from, to);

        await Assert.That(result.RequiresCustoms).IsTrue();
    }

    // ─── Null checks ────────────────────────────────────────

    [Test]
    public async Task NullFrom_Throws()
    {
        var to = new ShippingAddress { CountryCode = "US" };
        await Assert.That(() => CustomsTerritoryResolver.Evaluate(null!, to)).ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    public async Task NullTo_Throws()
    {
        var from = new ShippingAddress { CountryCode = "US" };
        await Assert.That(() => CustomsTerritoryResolver.Evaluate(from, null!)).ThrowsExactly<ArgumentNullException>();
    }

    // ─── Helper methods ─────────────────────────────────────

    [Test]
    public async Task GetCustomsZones_US_ReturnsFourZones()
    {
        var zones = CustomsTerritoryResolver.GetCustomsZones("US");
        await Assert.That(zones.Count).IsEqualTo(4);
    }

    [Test]
    public async Task GetCustomsZones_UnknownCountry_ReturnsEmpty()
    {
        var zones = CustomsTerritoryResolver.GetCustomsZones("ZZ");
        await Assert.That(zones).IsEmpty();
    }

    [Test]
    public async Task GetCountriesWithIntraCustoms_ReturnsNonEmpty()
    {
        var countries = CustomsTerritoryResolver.GetCountriesWithIntraCustoms();
        await Assert.That(countries).Contains("US");
        await Assert.That(countries).Contains("GB");
        await Assert.That(countries).Contains("ES");
    }
}
