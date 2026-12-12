using Lab14_Factory_Pattern.Payments;

Console.WriteLine("=== Lab 14: Factory Design Pattern (E-Commerce Payment Example) ===");
Console.WriteLine();

decimal orderAmount = 4500.00m;
string[] customerChoices = ["card", "jazzcash", "cod"];

foreach (string choice in customerChoices)
{
    // The client asks the factory for a payment object.
    // It does not create concrete classes directly.
    IPayment payment = PaymentFactory.Create(choice);

    Console.WriteLine($"Customer selected: {payment.Name}");
    payment.Pay(orderAmount);
    Console.WriteLine();
}

// Show how a new choice is handled through the same factory.
Console.WriteLine("Enter a payment type (card/jazzcash/cod) or press Enter to exit:");
string? input = Console.ReadLine();

if (!string.IsNullOrWhiteSpace(input))
{
    try
    {
        IPayment payment = PaymentFactory.Create(input);
        Console.WriteLine($"Customer selected: {payment.Name}");
        payment.Pay(orderAmount);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
    }
}

Console.WriteLine();
Console.WriteLine("Factory Pattern demo complete.");
