using MableCodeChallenge.Application.Interfaces;
using MableCodeChallenge.Models;

namespace MableCodeChallenge.Application;

public class TransactionProcessor : ITransactionProcessor
{
    public List<TransactionResult> ProcessTransactions(Dictionary<string, Account> accounts, IEnumerable<Transaction> transactions)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(transactions);

        var results = new List<TransactionResult>();

        foreach (var transaction in transactions)
        {
            var result = ProcessSingleTransaction(accounts, transaction);
            results.Add(result);
        }

        return results;
    }

    private TransactionResult ProcessSingleTransaction(Dictionary<string, Account> accounts, Transaction transaction)
    {
        if (!accounts.TryGetValue(transaction.FromAccountNumber, out var fromAccount))
        {
            return TransactionResult.Failed(transaction,
                $"From account {transaction.FromAccountNumber} not found");
        }

        if (!accounts.TryGetValue(transaction.ToAccountNumber, out var toAccount))
        {
            return TransactionResult.Failed(transaction,
                $"To account {transaction.ToAccountNumber} not found");
        }

        if (!fromAccount.CanWithdraw(transaction.Amount))
        {
            return TransactionResult.Failed(transaction,
                $"Insufficient funds in account {transaction.FromAccountNumber}. " +
                $"Balance: ${fromAccount.Balance:F2}, Required: ${transaction.Amount:F2}");
        }

        try
        {
            fromAccount.Withdraw(transaction.Amount);
            toAccount.Deposit(transaction.Amount);
            return TransactionResult.Successful(transaction);
        }
        catch (Exception ex)
        {
            return TransactionResult.Failed(transaction,
                $"Transaction failed: {ex.Message}");
        }
    }
}