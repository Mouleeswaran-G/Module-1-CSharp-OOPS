using PaymentProcessing;

List<PaymentProcessor> payments =
[
    new CreditCardProcessor(2500.00m, "**** **** **** 1234"),
    new PayPalProcessor(1499.50m, "customer@example.com")
];

Console.WriteLine("=== E-Commerce Checkout ===");

foreach (PaymentProcessor payment in payments)
{
    payment.ProcessPayment();
    payment.PrintReceipt();
    Console.WriteLine(new string('-', 35));
}
