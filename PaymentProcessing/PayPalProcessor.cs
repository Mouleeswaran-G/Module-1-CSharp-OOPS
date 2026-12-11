namespace PaymentProcessing;

public sealed class PayPalProcessor : PaymentProcessor
{
    private readonly string _accountEmail;

    public PayPalProcessor(decimal amount, string accountEmail)
        : base(amount)
    {
        _accountEmail = accountEmail;
    }

    public override void ProcessPayment()
    {
        Console.WriteLine($"Checking PayPal account {_accountEmail}...");
        Console.WriteLine("Simulating PayPal login verification...");
        Console.WriteLine($"PayPal payment of {Amount:C} was successful.");
    }
}
