namespace Lab14_Factory_Pattern.Payments;

// Factory: creates the correct payment object based on the selected type.
// The client does not need to know the concrete class names.
public static class PaymentFactory
{
    public static IPayment Create(string paymentType)
    {
        return paymentType.Trim().ToLower() switch
        {
            "card" => new CardPayment(),
            "jazzcash" => new JazzCashPayment(),
            "easypaisa" => new JazzCashPayment(),
            "cod" => new CashOnDeliveryPayment(),
            "cash" => new CashOnDeliveryPayment(),
            _ => throw new ArgumentException(
                $"Unknown payment type '{paymentType}'. Supported: card, jazzcash, easypaisa, cod, cash.")
        };
    }
}
