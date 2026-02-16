using MableCodeChallenge.Application;
using MableCodeChallenge.Models;
using Xunit;

namespace MableCodeChallenge.Tests;

public class TransactionProcessorTests
{
    private Dictionary<string, Account> CreateTestAccounts()
    {
        return new Dictionary<string, Account>
        {
            ["1111234522226789"] = new Account("1111234522226789", 5000m),
            ["1111234522221234"] = new Account("1111234522221234", 10000m),
            ["2222123433331212"] = new Account("2222123433331212", 550m),
            ["1212343433335665"] = new Account("1212343433335665", 1200m),
            ["3212343433335755"] = new Account("3212343433335755", 50000m)
        };
    }

    [Fact]
    public void ProcessTransactions_WithValidTransaction_ProcessesSuccessfully()
    {
        // Arrange
        var accounts = CreateTestAccounts();
        var processor = new TransactionProcessor();
        var transaction = new Transaction("1111234522226789", "1212343433335665", 500m);

        // Act
        var results = processor.ProcessTransactions(accounts, [transaction]);

        // Assert
        Assert.Single(results);
        Assert.True(results[0].Success);
        Assert.Equal(4500m, accounts["1111234522226789"].Balance);
        Assert.Equal(1700m, accounts["1212343433335665"].Balance);
    }

    [Fact]
    public void ProcessTransactions_WithInsufficientFunds_FailsGracefully()
    {
        // Arrange
        var accounts = CreateTestAccounts();
        var processor = new TransactionProcessor();
        var transaction = new Transaction("2222123433331212", "1111234522226789", 1000m);

        // Act
        var results = processor.ProcessTransactions(accounts, [transaction]);

        // Assert
        Assert.Single(results);
        Assert.False(results[0].Success);
        Assert.Contains("Insufficient funds", results[0].ErrorMessage);
        Assert.Equal(550m, accounts["2222123433331212"].Balance);
        Assert.Equal(5000m, accounts["1111234522226789"].Balance);
    }

    [Fact]
    public void ProcessTransactions_WithNonExistentFromAccount_Fails()
    {
        // Arrange
        var accounts = CreateTestAccounts();
        var processor = new TransactionProcessor();
        var transaction = new Transaction("9999999999999999", "1111234522226789", 100m);

        // Act
        var results = processor.ProcessTransactions(accounts, [transaction]);

        // Assert
        Assert.Single(results);
        Assert.False(results[0].Success);
        Assert.Contains("not found", results[0].ErrorMessage);
    }

    [Fact]
    public void ProcessTransactions_WithNonExistentToAccount_Fails()
    {
        // Arrange
        var accounts = CreateTestAccounts();
        var processor = new TransactionProcessor();
        var transaction = new Transaction("1111234522226789", "9999999999999999", 100m);

        // Act
        var results = processor.ProcessTransactions(accounts, [transaction]);

        // Assert
        Assert.Single(results);
        Assert.False(results[0].Success);
        Assert.Contains("not found", results[0].ErrorMessage);
    }

    [Fact]
    public void ProcessTransactions_WithMixedSuccessAndFailure_DoesntBlockSuccesses()
    {
        // Arrange
        var accounts = CreateTestAccounts();
        var processor = new TransactionProcessor();
        var transactions = new[]
        {
            new Transaction("1111234522226789", "1212343433335665", 500m), // Success
            new Transaction("2222123433331212", "1111234522226789", 1000m), // Fail
            new Transaction("3212343433335755", "1111234522226789", 1000m)  // Success
        };

        // Act
        var results = processor.ProcessTransactions(accounts, transactions);

        // Assert
        Assert.Equal(3, results.Count);
        Assert.True(results[0].Success);
        Assert.False(results[1].Success);
        Assert.True(results[2].Success);
        Assert.Equal(550m, accounts["2222123433331212"].Balance);
    }
}
