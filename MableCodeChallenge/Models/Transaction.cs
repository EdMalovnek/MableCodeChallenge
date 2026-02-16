namespace MableCodeChallenge.Models;

public record Transaction
{
    public string FromAccountNumber { get; init; }
    public string ToAccountNumber { get; init; }
    public decimal Amount { get; init; }

    public Transaction(string fromAccountNumber, string toAccountNumber, decimal amount)
    {
        if (string.IsNullOrWhiteSpace(fromAccountNumber))
            throw new ArgumentException("From account number cannot be empty", nameof(fromAccountNumber));

        if (string.IsNullOrWhiteSpace(toAccountNumber))
            throw new ArgumentException("To account number cannot be empty", nameof(toAccountNumber));

        if (amount <= 0)
            throw new ArgumentException("Transaction amount must be positive", nameof(amount));

        if (fromAccountNumber == toAccountNumber)
            throw new ArgumentException("Cannot transfer to the same account");

        FromAccountNumber = fromAccountNumber;
        ToAccountNumber = toAccountNumber;
        Amount = amount;
    }
}
