namespace CustomsLens;

public static partial class CustomsTerritoryResolver
{
    private static readonly Dictionary<string, List<CustomsZone>> Zones = new(StringComparer.OrdinalIgnoreCase)
    {
        ["US"] = new()
        {
            new("US-AS", "American Samoa", ["AS"], ["96799"],
                "Separate customs territory outside US customs zone."),
            new("US-GU", "Guam", ["GU"], ["969"],
                "Unincorporated territory outside US customs zone."),
            new("US-VI", "U.S. Virgin Islands", ["VI"], ["008"],
                "Duty-free territory. Customs inspection required from mainland."),
            new("US-MP", "Northern Mariana Islands", ["MP"], ["969"],
                "Separate customs territory with own regulations."),
        },

        ["GB"] = new()
        {
            new("GB-NIR", "Northern Ireland", ["NIR"], ["BT"],
                "Under Windsor Framework, goods from Great Britain to NI require customs procedures."),
        },

        ["ES"] = new()
        {
            new("ES-CN", "Canary Islands", ["CN"], ["35", "38"],
                "Outside EU VAT/customs territory for certain goods. Has own IGIC tax."),
            new("ES-CE", "Ceuta", ["CE"], ["51"],
                "Autonomous city outside EU customs and VAT territory."),
            new("ES-ML", "Melilla", ["ML"], ["52"],
                "Autonomous city outside EU customs and VAT territory."),
        },

        ["IT"] = new()
        {
            new("IT-LI", "Livigno", [], ["23030"],
                "Exclave outside EU customs/VAT territory. Duty-free zone."),
            new("IT-CO-CAMP", "Campione d'Italia", [], ["22060"],
                "Exclave in Swiss customs territory. Outside EU VAT."),
        },

        ["DE"] = new()
        {
            new("DE-HEL", "Heligoland", [], ["27498"],
                "Island outside EU customs/VAT territory. Duty-free zone."),
            new("DE-BUES", "Büsingen am Hochrhein", [], ["78266"],
                "Exclave in Swiss customs territory."),
        },

        ["NO"] = new()
        {
            new("NO-SJ", "Svalbard", [], ["917"],
                "Duty-free under the Svalbard Treaty. Not part of Norwegian customs territory."),
        },

        ["FI"] = new()
        {
            new("FI-AX", "Åland Islands", ["AX"], [],
                "Part of EU but outside EU VAT area. Customs declarations may apply."),
        },

        ["GR"] = new()
        {
            new("GR-ATHOS", "Mount Athos", [], ["630"],
                "Autonomous state with special VAT/customs exemptions."),
        },

        ["PT"] = new()
        {
            new("PT-20", "Azores", ["20"], [],
                "Autonomous region with reduced VAT. Some carriers require additional docs."),
            new("PT-30", "Madeira", ["30"], [],
                "Autonomous region with Free Trade Zone and special tax regime."),
        },

        ["AU"] = new()
        {
            new("AU-NF", "Norfolk Island", ["NF"], ["2899"],
                "External territory. Largely integrated since 2016 but some carriers still require customs docs."),
        },
    };
}
