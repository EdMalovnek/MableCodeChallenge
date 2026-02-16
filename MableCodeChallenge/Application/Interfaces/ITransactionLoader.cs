using MableCodeChallenge.Models;

namespace MableCodeChallenge.Application.Interfaces;

public interface ITransactionLoader
{
    IList<Transaction> LoadFromCsv(string filePath);
}
