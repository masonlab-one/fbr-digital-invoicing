namespace MasonLab.Fbr.DigitalInvoicing.Domain;

/// <summary>Buyer registration types accepted by FBR DI.</summary>
public static class BuyerRegistrationTypes
{
    /// <summary>The buyer is registered for sales tax.</summary>
    public const string Registered = "Registered";
    /// <summary>The buyer is not registered (an end consumer or unregistered business).</summary>
    public const string Unregistered = "Unregistered";
}
