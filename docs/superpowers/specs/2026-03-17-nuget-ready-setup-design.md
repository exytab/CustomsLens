# NuGet-Ready Setup for Exytab.CustomsLens

## Context

CustomsLens is a zero-dependency offline .NET library that determines whether a shipment requires customs clearance, including intra-country cases (US→Guam, GB→Northern Ireland, ES→Canary Islands, etc.). The prototype is complete: `CustomsTerritoryResolver.cs` contains all logic, models, and zone data. The goal is to make it publishable as a proper NuGet package.

**Current state problems:**
- `CustomsLens.csproj` has no NuGet metadata at all
- NuGet metadata was accidentally placed in `CustomsLensTests.csproj` (wrong project)
- All types + logic + zone data live in one 269-line file
- `README.md` references `dotnet add package CustomsLens` (wrong ID)

**Constraints:** net10.0 only, no CI/CD, zone data stays as hardcoded C# dictionary.

---

## 1. File Structure

Split `CustomsTerritoryResolver.cs` into 6 focused files using `partial class` for zone data:

```
CustomsLens/
├── CustomsLens.csproj
├── CustomsTerritoryResolver.cs          ← public API + resolution logic
├── CustomsTerritoryResolver.Data.cs     ← partial class, Zones dictionary only
├── ShippingAddress.cs
├── CustomsZone.cs
├── CustomsResult.cs
└── CustomsReason.cs
```

**Rationale for `partial`:** The `Zones` dictionary is `private static readonly` — it must stay a private member of `CustomsTerritoryResolver`. Using `partial class` keeps that invariant while separating the data from the logic in the filesystem.

---

## 2. `CustomsLens.csproj`

Replace the minimal stub with a full NuGet-ready project file:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <!-- Build -->
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <Deterministic>true</Deterministic>

    <!-- XML docs → IntelliSense for consumers -->
    <GenerateDocumentationFile>true</GenerateDocumentationFile>

    <!-- NuGet metadata -->
    <PackageId>Exytab.CustomsLens</PackageId>
    <Version>0.1.0</Version>
    <Authors>exytab</Authors>
    <Description>Offline .NET library to determine if a shipment requires customs clearance — including intra-country cases like US→Guam, GB→Northern Ireland, Spain→Canary Islands. Zero dependencies.</Description>
    <PackageTags>customs;shipping;territory;intra-country;iso3166;trade;clearance</PackageTags>
    <PackageLicenseExpression>MIT</PackageLicenseExpression>
    <PackageReadmeFile>README.md</PackageReadmeFile>
    <RepositoryUrl>https://github.com/exytab/CustomsLens</RepositoryUrl>
    <RepositoryType>git</RepositoryType>

    <!-- Symbols (.snupkg) → F12 debugging for consumers -->
    <IncludeSymbols>true</IncludeSymbols>
    <SymbolPackageFormat>snupkg</SymbolPackageFormat>

    <!-- SourceLink → symbol click navigates to real GitHub source -->
    <PublishRepositoryUrl>true</PublishRepositoryUrl>
    <EmbedUntrackedSources>true</EmbedUntrackedSources>
  </PropertyGroup>

  <ItemGroup>
    <None Include="../README.md" Pack="true" PackagePath="/" />
  </ItemGroup>

  <ItemGroup>
    <!-- PrivateAssets=All → not a transitive dependency for consumers -->
    <PackageReference Include="Microsoft.SourceLink.GitHub" Version="8.0.0" PrivateAssets="All" />
  </ItemGroup>
</Project>
```

---

## 3. `CustomsLensTests.csproj`

Remove all NuGet metadata (it was placed here by mistake). Final form:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="TUnit" Version="1.19.57" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\CustomsLens\CustomsLens.csproj" />
  </ItemGroup>
</Project>
```

---

## 4. README.md

Single change — fix the install command:

```diff
-dotnet add package CustomsLens
+dotnet add package Exytab.CustomsLens
```

---

## Out of Scope

- CI/CD (GitHub Actions) — not needed
- Multi-targeting (net6.0/net8.0/netstandard2.0) — net10.0 only
- Externalized zone data (JSON/embedded resource) — kept as C# dictionary
- `Directory.Build.props` — single library, not needed
