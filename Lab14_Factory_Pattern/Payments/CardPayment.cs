namespace Lab14_Factory_Pattern.Payments;

// Concrete product: handles card payments.
public class CardPayment : IPayment
{
    public string Name => "Card Payment";

    public void Pay(decimal amount)
    {
        Console.WriteLine($"[Card] Paid Rs. {amount:N2} using credit/debit card.");
    }
}
