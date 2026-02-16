using CsvHelper;
using CsvHelper.Configuration;
using MableCodeChallenge.Application.Interfaces;
using MableCodeChallenge.Models;
using System.Globalization;

namespace MableCodeChallenge.Application;

public class AccountLoader : IAccountLoader
{
    public Dictionary<string, Account> LoadFromCsv(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Account balance file not found: {filePath}");

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = false,
            TrimOptions = TrimOptions.Trim
        });

        var records = csv.GetRecords<Account>();

        return records.ToDictionary(
            r => r.AccountNumber,
            r => new Account(r.AccountNumber, r.Balance));
    }
}
