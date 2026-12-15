namespace MasonLab.Fbr.DigitalInvoicing.Qr;

/// <summary>QR error correction level. Higher levels survive more damage but hold less text.</summary>
public enum QrErrorCorrection
{
    /// <summary>Recovers about 7% damage.</summary>
    Low,
    /// <summary>Recovers about 15% damage.</summary>
    Medium,
    /// <summary>Recovers about 25% damage.</summary>
    Quartile,
    /// <summary>Recovers about 30% damage.</summary>
    High,
}
