namespace Lab15_Observer_Pattern.Observers;

// Concrete observer: sends email updates.
public class EmailNotifier : IOrderObserver
{
    public void Update(string orderId, string status)
    {
        Console.WriteLine($"  [Email] Customer notified: Order {orderId} is now '{status}'.");
    }
}
