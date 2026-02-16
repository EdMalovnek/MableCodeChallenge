using MableCodeChallenge.Application;
using MableCodeChallenge.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MableCodeChallenge;

class Program
{
    static void Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();
        
        try
        {
            Console.WriteLine("Mable Banking Transaction Processor\n");

            var accountBalancesPath = "mable_account_balances.csv";
            var transactionsPath = "mable_transactions.csv";

            Console.WriteLine($"Account Balances: {accountBalancesPath}");
            Console.WriteLine($"Transactions: {transactionsPath}\n");

            var service = host.Services.GetRequiredService<ITransactionService>();
            var report = service.ProcessTransactions(accountBalancesPath, transactionsPath);

            report.PrintSummary();

            Console.WriteLine("\nProcessing Complete");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
            Environment.Exit(1);
        }
    }

    private static IHostBuilder CreateHostBuilder(string[] args)
    {
        return Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                services.AddTransient<IAccountLoader, AccountLoader>();
                services.AddTransient<ITransactionLoader, TransactionLoader>();
                services.AddTransient<ITransactionService, TransactionService>();
                services.AddTransient<ITransactionProcessor, TransactionProcessor>();
            });
    }
}
