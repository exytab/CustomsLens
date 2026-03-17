# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

**Exytab.CustomsLens** — offline .NET 10 library that determines whether a shipment requires customs clearance, including intra-country cases where both addresses share the same country code but belong to different customs territories (e.g. US mainland → Guam, GB → Northern Ireland, ES → Canary Islands).

Zero dependencies. MIT license.

## Commands

```bash
# Build library
dotnet build CustomsLens/CustomsLens.csproj

# Run tests (TUnit on .NET 10 requires dotnet run, not dotnet test)
dotnet run --project CustomsLensTests/CustomsLensTests.csproj

# Run a single test by name
dotnet run --project CustomsLensTests/CustomsLensTests.csproj -- --filter "TestName"

# Create NuGet package (output: CustomsLens/bin/Release/)
dotnet pack CustomsLens/CustomsLens.csproj -c Release
```

## Architecture

Two projects in `CustomsLens.slnx`:

- **`CustomsLens/`** — the library
- **`CustomsLensTests/`** — TUnit tests

### Library structure

The library has a single public entry point: `CustomsTerritoryResolver` (static class). The source is split across files:

| File | Contents |
|------|----------|
| `CustomsTerritoryResolver.cs` | Public API + resolution logic (`Evaluate`, `GetCustomsZones`, `GetCountriesWithIntraCustoms`) |
| `CustomsTerritoryResolver.Data.cs` | `partial class` — the `Zones` dictionary (hardcoded zone data) |
| `ShippingAddress.cs` | Input record (CountryCode, StateCode, PostalCode) |
| `CustomsZone.cs` | Zone descriptor (Id, Name, StateCodes, PostalPrefixes, Notes) |
| `CustomsResult.cs` | Output record (RequiresCustoms, Reason, Description, FromZone, ToZone) |
| `CustomsReason.cs` | Enum: InternationalShipment / DomesticShipment / SameCustomsZone / IntraCountryCustomsTerritory |

### Resolution logic

`Evaluate(from, to)` follows this flow:
1. Different country codes → `InternationalShipment` (always requires customs)
2. Same country → look up both addresses in `Zones` by state code or postal prefix
3. Both in mainland (no zone match) → `DomesticShipment`
4. Both in same zone → `SameCustomsZone`
5. One in a zone, other not (or different zones) → `IntraCountryCustomsTerritory`

### Adding a new territory

Add an entry to the `Zones` dictionary in `CustomsTerritoryResolver.Data.cs`. Each `CustomsZone` takes: id, name, state codes array, postal prefix array, notes string.

## NuGet package

Package ID: `Exytab.CustomsLens` — includes SourceLink, XML docs, and `.snupkg` symbols.
