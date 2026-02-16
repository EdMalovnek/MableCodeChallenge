using MableCodeChallenge.Models;

namespace MableCodeChallenge.Application.Interfaces;

public interface ITransactionService
{
    Report ProcessTransactions(string accountBalancesPath, string transactionsPath);
}
