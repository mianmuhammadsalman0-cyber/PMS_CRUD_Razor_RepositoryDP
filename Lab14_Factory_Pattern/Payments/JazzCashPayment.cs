namespace Lab14_Factory_Pattern.Payments;

// Concrete product: handles JazzCash / Easypaisa wallet payments.
public class JazzCashPayment : IPayment
{
    public string Name => "JazzCash / Easypaisa";

    public void Pay(decimal amount)
    {
        Console.WriteLine($"[Wallet] Paid Rs. {amount:N2} using JazzCash/Easypaisa.");
    }
}
