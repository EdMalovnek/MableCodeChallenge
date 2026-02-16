using MableCodeChallenge.Models;
using Xunit;

namespace MableCodeChallenge.Tests;

public class AccountTests
{
    [Fact]
    public void Account_WithValidData_CreatesSuccessfully()
    {
        // Arrange & Act
        var account = new Account("1111234522226789", 1000m);

        // Assert
        Assert.Equal("1111234522226789", account.AccountNumber);
        Assert.Equal(1000m, account.Balance);
    }

    [Fact]
    public void Account_WithNegativeBalance_ThrowsException()
    {
        // Arrange, Act & Assert
        Assert.Throws<ArgumentException>(() => new Account("1111234522226789", -100m));
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("12345678901234567")]
    public void Account_WithInvalidAccountNumber_ThrowsException(string accountNumber)
    {
        // Arrange, Act & Assert
        Assert.Throws<ArgumentException>(() => new Account(accountNumber, 1000m));
    }

    [Fact]
    public void Deposit_WithValidAmount_IncreasesBalance()
    {
        // Arrange
        var account = new Account("1111234522226789", 1000m);

        // Act
        account.Deposit(500m);

        // Assert
        Assert.Equal(1500m, account.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Deposit_WithInvalidAmount_ThrowsException(decimal amount)
    {
        // Arrange
        var account = new Account("1111234522226789", 1000m);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => account.Deposit(amount));
    }

    [Fact]
    public void Withdraw_WithSufficientFunds_DecreasesBalance()
    {
        // Arrange
        var account = new Account("1111234522226789", 1000m);

        // Act
        account.Withdraw(300m);

        // Assert
        Assert.Equal(700m, account.Balance);
    }

    [Fact]
    public void Withdraw_WithInsufficientFunds_ThrowsException()
    {
        // Arrange
        var account = new Account("1111234522226789", 1000m);

        // Act & Assert
        Assert.Throws<InsufficientFundsException>(() => account.Withdraw(1001m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Withdraw_WithInvalidAmount_ThrowsException(decimal amount)
    {
        // Arrange
        var account = new Account("1111234522226789", 1000m);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => account.Withdraw(amount));
    }

    [Theory]
    [InlineData(1000, 500, true)]
    [InlineData(1000, 1000, true)]
    [InlineData(1000, 1001, false)]
    [InlineData(0, 0.01, false)]
    public void CanWithdraw_ReturnsCorrectResult(decimal balance, decimal amount, bool expected)
    {
        // Arrange
        var account = new Account("1111234522226789", balance);

        // Act
        var canWithdraw = account.CanWithdraw(amount);

        // Assert
        Assert.Equal(expected, canWithdraw);
    }

    [Fact]
    public void MultipleTransactions_UpdateBalanceCorrectly()
    {
        // Arrange
        var account = new Account("1111234522226789", 1000m);

        // Act
        account.Deposit(500m);
        account.Withdraw(200m);
        account.Deposit(100m);
        account.Withdraw(50m);

        // Assert
        Assert.Equal(1350m, account.Balance);
    }
}
