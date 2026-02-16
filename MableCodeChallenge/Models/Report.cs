namespace MableCodeChallenge.Models
{
    public class Report
    {
        public Dictionary<string, Account> Accounts { get; }
        public List<TransactionResult> Results { get; }

        public int SuccessfulCount => Results.Count(r => r.Success);
        public int FailedCount => Results.Count(r => !r.Success);

        public Report(Dictionary<string, Account> accounts, List<TransactionResult> results)
        {
            Accounts = accounts;
            Results = results;
        }

        public void PrintSummary()
        {
            Console.WriteLine("\nTransaction Processing Summary:");
            Console.WriteLine($"Total Transactions: {Results.Count}");
            Console.WriteLine($"Successful: {SuccessfulCount}");
            Console.WriteLine($"Failed: {FailedCount}");

            if (FailedCount > 0)
            {
                Console.WriteLine("\nFailed Transactions:");
                foreach (var result in Results.Where(r => !r.Success))
                {
                    Console.WriteLine($"From: {result.Transaction.FromAccountNumber}, " +
                                    $"To: {result.Transaction.ToAccountNumber}, " +
                                    $"Amount: ${result.Transaction.Amount:F2}");
                    Console.WriteLine($"  Reason: {result.ErrorMessage}");
                }
            }

            Console.WriteLine("\nFinal Account Balances:");
            foreach (var account in Accounts.Values.OrderBy(a => a.AccountNumber))
            {
                Console.WriteLine($"{account.AccountNumber}: ${account.Balance:F2}");
            }
        }
    }
}
