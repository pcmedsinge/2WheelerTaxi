namespace TwoWheelerTaxi.Domain.Enums;

/// <summary>
/// Represents the payment method used for a transaction.
/// </summary>
public enum PaymentMethod
{
    /// <summary>
    /// Cash payment to rider.
    /// </summary>
    Cash = 0,

    /// <summary>
    /// UPI payment (PhonePe, GPay, etc.).
    /// </summary>
    UPI = 1,

    /// <summary>
    /// Wallet payment (in-app wallet).
    /// </summary>
    Wallet = 2,

    /// <summary>
    /// Card payment (Credit/Debit).
    /// </summary>
    Card = 3
}
