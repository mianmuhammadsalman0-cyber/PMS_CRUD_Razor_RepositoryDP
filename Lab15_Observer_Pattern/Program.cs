using Lab15_Observer_Pattern.Observers;

Console.WriteLine("=== Lab 15: Observer Design Pattern (E-Commerce Order Status Example) ===");

var orderService = new OrderService();

// Attach observers.
var email = new EmailNotifier();
var sms = new SmsNotifier();
var inventory = new InventoryNotifier();

orderService.Attach(email);
orderService.Attach(sms);
orderService.Attach(inventory);

// Business event: order status changes, all observers get notified.
orderService.UpdateOrderStatus("ORD-1024", "Confirmed");
orderService.UpdateOrderStatus("ORD-1024", "Shipped");

// Detach one observer at runtime.
Console.WriteLine();
orderService.Detach(sms);

orderService.UpdateOrderStatus("ORD-1024", "Delivered");

Console.WriteLine();
Console.WriteLine("Observer Pattern demo complete.");
