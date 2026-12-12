namespace Lab15_Observer_Pattern.Observers;

// Concrete subject: stores observers and notifies them when order status changes.
public class OrderService : IOrderSubject
{
    private readonly List<IOrderObserver> _observers = new();

    public void Attach(IOrderObserver observer)
    {
        _observers.Add(observer);
        Console.WriteLine($"[System] Attached observer: {observer.GetType().Name}");
    }

    public void Detach(IOrderObserver observer)
    {
        _observers.Remove(observer);
        Console.WriteLine($"[System] Detached observer: {observer.GetType().Name}");
    }

    public void Notify(string orderId, string status)
    {
        Console.WriteLine($"[System] Notifying {_observers.Count} observer(s)...");
        foreach (IOrderObserver observer in _observers)
        {
            observer.Update(orderId, status);
        }
    }

    public void UpdateOrderStatus(string orderId, string status)
    {
        Console.WriteLine();
        Console.WriteLine($"Order {orderId} status changed to: {status}");
        Notify(orderId, status);
    }
}
