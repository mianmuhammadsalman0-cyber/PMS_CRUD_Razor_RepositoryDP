namespace Lab15_Observer_Pattern.Observers;

// Concrete observer: updates inventory/shipping team.
public class InventoryNotifier : IOrderObserver
{
    public void Update(string orderId, string status)
    {
        Console.WriteLine($"  [Inventory] Stock/shipping team updated for Order {orderId}: '{status}'.");
    }
}
