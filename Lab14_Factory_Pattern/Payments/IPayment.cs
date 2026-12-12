namespace Lab14_Factory_Pattern.Payments;

// Product interface: defines the common behavior for all payment types.
public interface IPayment
{
    string Name { get; }
    void Pay(decimal amount);
}
