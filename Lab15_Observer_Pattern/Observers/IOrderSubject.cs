namespace Lab15_Observer_Pattern.Observers;

// Subject interface: manages observers and notifies them.
public interface IOrderSubject
{
    void Attach(IOrderObserver observer);
    void Detach(IOrderObserver observer);
    void Notify(string orderId, string status);
}
