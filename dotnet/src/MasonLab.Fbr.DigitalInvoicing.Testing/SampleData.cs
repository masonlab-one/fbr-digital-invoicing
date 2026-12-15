using MasonLab.Fbr.DigitalInvoicing.Application.Dtos;

namespace MasonLab.Fbr.DigitalInvoicing.Testing;

/// <summary>Small illustrative reference data. IDs are placeholders, not FBR's real codes.</summary>
public static class SampleData
{
    /// <summary>Provinces, by FBR's province names.</summary>
    public static readonly IReadOnlyList<FbrProvince> Provinces =
    [
        new(1, "PUNJAB"), new(2, "SINDH"), new(3, "KHYBER PAKHTUNKHWA"), new(4, "BALOCHISTAN"),
        new(5, "CAPITAL TERRITORY"), new(6, "GILGIT BALTISTAN"), new(7, "AZAD JAMMU AND KASHMIR"),
    ];

    /// <summary>Units of measure.</summary>
    public static readonly IReadOnlyList<FbrUom> Uoms = [new(1, "Numbers, pieces, units"), new(2, "MT"), new(3, "KG"), new(4, "KWH")];
    /// <summary>Document types.</summary>
    public static readonly IReadOnlyList<FbrDocType> DocTypes = [new(4, "Sale Invoice"), new(9, "Debit Note")];
    /// <summary>PCT/HS codes.</summary>
    public static readonly IReadOnlyList<FbrHsCode> HsCodes = [new("0101.2100", "Pure-bred breeding horses"), new("7214.1010", "Steel bars")];
    /// <summary>Transaction (sale) types.</summary>
    public static readonly IReadOnlyList<FbrTransactionType> TransactionTypes = [new(18, "Goods at standard rate (default)")];
    /// <summary>Sale type rates.</summary>
    public static readonly IReadOnlyList<FbrRate> Rates = [new(413, "18%", 18m)];
}
