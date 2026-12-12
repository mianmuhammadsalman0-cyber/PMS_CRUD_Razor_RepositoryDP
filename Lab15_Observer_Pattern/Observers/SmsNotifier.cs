namespace Lab15_Observer_Pattern.Observers;

// Concrete observer: sends SMS updates.
public class SmsNotifier : IOrderObserver
{
    public void Update(string orderId, string status)
    {
        Console.WriteLine($"  [SMS] Customer notified: Order {orderId} is now '{status}'.");
    }
}
