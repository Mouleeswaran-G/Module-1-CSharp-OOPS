namespace PaymentProcessing;

public abstract class PaymentProcessor
{
    protected decimal Amount { get; }

    protected PaymentProcessor(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount), "Payment amount must be greater than zero.");
        }

        Amount = amount;
    }

    public abstract void ProcessPayment();

    public void PrintReceipt()
    {
        Console.WriteLine($"Receipt: Payment amount = {Amount:C}");
    }
}
