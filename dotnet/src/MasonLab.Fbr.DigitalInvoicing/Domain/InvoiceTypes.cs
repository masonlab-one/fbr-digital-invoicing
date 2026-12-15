namespace MasonLab.Fbr.DigitalInvoicing.Domain;

/// <summary>Invoice document types accepted by FBR DI.</summary>
public static class InvoiceTypes
{
    /// <summary>A normal sale invoice.</summary>
    public const string SaleInvoice = "Sale Invoice";
    /// <summary>A debit note against an earlier invoice; needs <see cref="FbrInvoice.InvoiceRefNo"/>.</summary>
    public const string DebitNote = "Debit Note";
}
