using MableCodeChallenge.Models;

namespace MableCodeChallenge.Application.Interfaces;

public interface ITransactionProcessor
{
    List<TransactionResult> ProcessTransactions(Dictionary<string, Account> accounts, IEnumerable<Transaction> transactions);
}
