namespace MableCodeChallenge.Models;

public class Account
{
    public string AccountNumber { get; }
    public decimal Balance { get; private set; }

    public Account(string accountNumber, decimal initialBalance)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new ArgumentException("Account number cannot be empty", nameof(accountNumber));

        if (accountNumber.Length != 16)
            throw new ArgumentException("Account number must be 16 digits", nameof(accountNumber));

        if (initialBalance < 0)
            throw new ArgumentException("Initial balance cannot be negative", nameof(initialBalance));

        AccountNumber = accountNumber;
        Balance = initialBalance;
    }

    public bool CanWithdraw(decimal amount)
    {
        return Balance - amount >= 0;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Withdrawal amount must be greater than 0", nameof(amount));

        if (!CanWithdraw(amount))
            throw new InsufficientFundsException(
                $"Account {AccountNumber} has insufficient funds. Balance: ${Balance}, Requested: ${amount}");

        Balance -= amount;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit amount must be greater than 0", nameof(amount));

        Balance += amount;
    }
}
