namespace Lab14_Factory_Pattern.Payments;

// Concrete product: handles cash on delivery.
public class CashOnDeliveryPayment : IPayment
{
    public string Name => "Cash on Delivery";

    public void Pay(decimal amount)
    {
        Console.WriteLine($"[COD] Order placed for Rs. {amount:N2}. Pay cash on delivery.");
    }
}
