namespace MasonLab.Fbr.DigitalInvoicing.Validation;

/// <summary>Sale type descriptions used in FBR's sandbox scenarios (spec v1.12).</summary>
public static class FbrSaleTypes
{
    public const string StandardRate = "Goods at standard rate (default)";
    public const string ReducedRate = "Goods at Reduced Rate";
    public const string Exempt = "Exempt goods";
    public const string ZeroRate = "Goods at zero-rate";
    public const string ThirdSchedule = "3rd Schedule Goods";
    public const string Sro297Of2023 = "Goods as per SRO.297(|)/2023";

    /// <summary>Sale types for which FBR expects an SRO schedule and item serial number.</summary>
    public static readonly IReadOnlySet<string> RequireSro = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        ReducedRate, Exempt, ZeroRate, Sro297Of2023,
    };

    /// <summary>Sale types for which FBR expects the fixed/notified or retail price.</summary>
    public static readonly IReadOnlySet<string> RequireRetailPrice = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        ThirdSchedule,
    };
}
