using CsvHelper.Configuration;
using CsvHelper;
using MableCodeChallenge.Application.Interfaces;
using MableCodeChallenge.Models;
using System.Globalization;

namespace MableCodeChallenge.Application;

public class TransactionLoader : ITransactionLoader
{
    public IList<Transaction> LoadFromCsv(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Transaction file not found: {filePath}");

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = false,
            TrimOptions = TrimOptions.Trim
        });

        var records = csv.GetRecords<Transaction>();

        return records.ToList();
    }
}
