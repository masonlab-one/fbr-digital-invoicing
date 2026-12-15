using MasonLab.Fbr.DigitalInvoicing.Domain;

namespace MasonLab.Fbr.DigitalInvoicing.Infrastructure;

internal static class FbrEndpoints
{
    public static string PostInvoice(FbrEnvironment env) =>
        env == FbrEnvironment.Sandbox ? "di_data/v1/di/postinvoicedata_sb" : "di_data/v1/di/postinvoicedata";

    public static string ValidateInvoice(FbrEnvironment env) =>
        env == FbrEnvironment.Sandbox ? "di_data/v1/di/validateinvoicedata_sb" : "di_data/v1/di/validateinvoicedata";

    public const string Provinces = "pdi/v1/provinces";
    public const string DocTypes = "pdi/v1/doctypecode";
    public const string HsCodes = "pdi/v1/itemdesccode";
    public const string SroItemCodes = "pdi/v1/sroitemcode";
    public const string TransactionTypes = "pdi/v1/transtypecode";
    public const string Uoms = "pdi/v1/uom";
    public const string SroSchedule = "pdi/v1/SroSchedule";
    public const string SaleTypeToRate = "pdi/v2/SaleTypeToRate";
    public const string HsUom = "pdi/v2/HS_UOM";
    public const string SroItem = "pdi/v2/SROItem";
    public const string Statl = "dist/v1/statl";
    public const string RegistrationType = "dist/v1/Get_Reg_Type";
}
