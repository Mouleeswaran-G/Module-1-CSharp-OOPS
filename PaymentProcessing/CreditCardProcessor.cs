namespace PaymentProcessing;

public sealed class CreditCardProcessor : PaymentProcessor
{
    private readonly string _maskedCardNumber;

    public CreditCardProcessor(decimal amount, string maskedCardNumber)
        : base(amount)
    {
        _maskedCardNumber = maskedCardNumber;
    }

    public override void ProcessPayment()
    {
        Console.WriteLine($"Validating card {_maskedCardNumber}...");
        Console.WriteLine("Simulating credit-card authorization...");
        Console.WriteLine($"Credit-card payment of {Amount:C} was successful.");
    }
}
