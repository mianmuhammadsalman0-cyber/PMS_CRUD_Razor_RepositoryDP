namespace Lab15_Observer_Pattern.Observers;

// Observer interface: any class that wants order updates implements this.
public interface IOrderObserver
{
    void Update(string orderId, string status);
}
