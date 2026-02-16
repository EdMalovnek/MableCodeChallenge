using CsvHelper.TypeConversion;
using MableCodeChallenge.Application;
using MableCodeChallenge.Application.Interfaces;
using Xunit;

namespace MableCodeChallenge.Tests;

public class IntegrationTests
{
    private const string TestDataDirectory = "TestData";

    public IntegrationTests()
    {
        if (!Directory.Exists(TestDataDirectory))
        {
            Directory.CreateDirectory(TestDataDirectory);
        }
    }

    private ITransactionService CreateService()
    {
        IAccountLoader accountLoader = new AccountLoader();
        ITransactionLoader transactionLoader = new TransactionLoader();
        ITransactionProcessor transactionProcessor = new TransactionProcessor();
        return new TransactionService(accountLoader, transactionLoader, transactionProcessor);
    }

    [Fact]
    public void EndToEnd_WithProvidedSampleData_ProcessesCorrectly()
    {
        // Arrange
        var accountsPath = CreateSampleAccountsFile();
        var transactionsPath = CreateSampleTransactionsFile();
        var service = CreateService();

        // Act
        var report = service.ProcessTransactions(accountsPath, transactionsPath);

        // Assert
        Assert.Equal(4, report.SuccessfulCount);
        Assert.Equal(0, report.FailedCount);
        Assert.Equal(4820.50m, report.Accounts["1111234522226789"].Balance);
        Assert.Equal(9974.40m, report.Accounts["1111234522221234"].Balance);
        Assert.Equal(1550m, report.Accounts["2222123433331212"].Balance);
        Assert.Equal(1725.60m, report.Accounts["1212343433335665"].Balance);
        Assert.Equal(48679.50m, report.Accounts["3212343433335755"].Balance);
    }

    [Fact]
    public void EndToEnd_WithInsufficientFunds_ReportsFailure()
    {
        // Arrange
        var accountsPath = Path.Combine(TestDataDirectory, "accounts_insufficient.csv");
        var transactionsPath = Path.Combine(TestDataDirectory, "transactions_insufficient.csv");

        File.WriteAllText(accountsPath, 
            "1111111111111111,100.00\n" +
            "2222222222222222,500.00\n");

        File.WriteAllText(transactionsPath,
            "1111111111111111,2222222222222222,200.00\n");

        var service = CreateService();

        // Act
        var report = service.ProcessTransactions(accountsPath, transactionsPath);

        // Assert
        Assert.Equal(0, report.SuccessfulCount);
        Assert.Equal(1, report.FailedCount);
        Assert.Equal(100m, report.Accounts["1111111111111111"].Balance);
        Assert.Equal(500m, report.Accounts["2222222222222222"].Balance);
    }

    [Fact]
    public void EndToEnd_WithFalseAccount_ReportsFailure()
    {
        // Arrange
        var accountsPath = Path.Combine(TestDataDirectory, "accounts_missing.csv");
        var transactionsPath = Path.Combine(TestDataDirectory, "transactions_missing.csv");

        File.WriteAllText(accountsPath,
            "1111111111111111,1000.00\n");

        File.WriteAllText(transactionsPath,
            "1111111111111111,fake_account,100.00\n");

        var service = CreateService();

        // Act
        var report = service.ProcessTransactions(accountsPath, transactionsPath);

        // Assert
        Assert.Equal(0, report.SuccessfulCount);
        Assert.Equal(1, report.FailedCount);
    }

    [Fact]
    public void CsvAccountLoader_WithInvalidBalance_ThrowsException()
    {
        // Arrange
        var filePath = Path.Combine(TestDataDirectory, "invalid_balance.csv");
        File.WriteAllText(filePath,
            "1111111111111111,sneaky_string_not_a_number\n");

        var loader = new AccountLoader();

        // Act & Assert
        Assert.Throws<TypeConverterException>(() => loader.LoadFromCsv(filePath));
    }

    [Fact]
    public void CsvTransactionLoader_WithInvalidAmount_ThrowsException()
    {
        // Arrange
        var filePath = Path.Combine(TestDataDirectory, "invalid_transaction.csv");
        File.WriteAllText(filePath,
            "1111111111111111,2222222222222222,sneaky_string_not_a_number\n");

        var loader = new TransactionLoader();

        // Act & Assert
        Assert.Throws<TypeConverterException>(() => loader.LoadFromCsv(filePath));
    }

    private string CreateSampleAccountsFile()
    {
        var path = Path.Combine(TestDataDirectory, "sample_accounts.csv");
        File.WriteAllText(path,
            "1111234522226789,5000.00\n" +
            "1111234522221234,10000.00\n" +
            "2222123433331212,550.00\n" +
            "1212343433335665,1200.00\n" +
            "3212343433335755,50000.00\n");
        return path;
    }

    private string CreateSampleTransactionsFile()
    {
        var path = Path.Combine(TestDataDirectory, "sample_transactions.csv");
        File.WriteAllText(path,
            "1111234522226789,1212343433335665,500.00\n" +
            "3212343433335755,2222123433331212,1000.00\n" +
            "3212343433335755,1111234522226789,320.50\n" +
            "1111234522221234,1212343433335665,25.60\n");
        return path;
    }
}
