namespace MableCodeChallenge.Models;

public class TransactionResult
{
    public Transaction Transaction { get; }
    public bool Success { get; }
    public string? ErrorMessage { get; }

    private TransactionResult(Transaction transaction, bool success, string? errorMessage = null)
    {
        Transaction = transaction;
        Success = success;
        ErrorMessage = errorMessage;
    }

    public static TransactionResult Successful(Transaction transaction)
    {
        return new TransactionResult(transaction, true);
    }

    public static TransactionResult Failed(Transaction transaction, string errorMessage)
    {
        return new TransactionResult(transaction, false, errorMessage);
    }
}
