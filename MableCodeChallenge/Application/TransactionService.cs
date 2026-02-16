using MableCodeChallenge.Application.Interfaces;
using MableCodeChallenge.Models;

namespace MableCodeChallenge.Application;

public class TransactionService(IAccountLoader accountLoader, ITransactionLoader transactionLoader, ITransactionProcessor processor) : ITransactionService
{
    private readonly IAccountLoader _accountLoader = accountLoader;
    private readonly ITransactionLoader _transactionLoader = transactionLoader;
    private readonly ITransactionProcessor _processor = processor;

    public Report ProcessTransactions(string accountBalancesPath, string transactionsPath)
    {
        var accounts = _accountLoader.LoadFromCsv(accountBalancesPath);
        Console.WriteLine($"Loaded {accounts.Count} accounts successfully");

        var transactions = _transactionLoader.LoadFromCsv(transactionsPath);
        Console.WriteLine($"Loaded {transactions.Count} transactions successfully");

        var results = _processor.ProcessTransactions(accounts, transactions);

        return new Report(accounts, results);
    }
}